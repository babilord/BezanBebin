using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using DotNet.RateLimiter.ActionFilters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;
using System.Net.NetworkInformation;
using BezanBebinApi.Core.GlobalService.Contract;
using BezanBebinApi.DAL.SqlRepositories;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Identity;
using BezanBebinApi.DAL.Model.SqlModels;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.WebUtilities;
using BezanBebinApi.Core.Services;
using System.Text;
using System.Xml.Linq;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.AuthViewModel;
using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Validation;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthorizationService _authorizationService;
    private readonly ISMSService _smsService;
    private readonly IEmailService _emailService;
    private readonly AppUserRepository _appUserRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public AuthController(IAuthorizationService authorizationService,
            ISMSService smsService,
            IEmailService emailService,
            AppUserRepository appUserRepository,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IWebHostEnvironment webHostEnvironment)
    {
        _authorizationService = authorizationService;
        _smsService = smsService;
        _emailService = emailService;
        _appUserRepository = appUserRepository;
        _userManager = userManager;
        _signInManager = signInManager;
        _webHostEnvironment = webHostEnvironment;
    }

    [HttpPost(nameof(SignUp))]
    [AllowAnonymous]
    //[ValidateModelState]
    public async Task<IActionResult> SignUp([FromBody] SignUpViewModel model)
    {

        ResultViewModel res = new ResultViewModel()
        {
            Status = ResultStatusEnum.Error,
            Message = "The Verify type entered is wrong"
        };
        model.UserName = $"bb{model.PhoneNumber.PhoneNumberNormal()}";
        if (!ModelState.IsValid)
        {
            res.MessageList = ModelState.ToList();
            return BadRequest(res);
        }

        try
        {
            string verificationCode = "";

            if (model.verifyByType == VerifyByTypeEnum.Sms)
            {
                var otpResult = await _smsService.GetVerificationCode(model.PhoneNumber);
                if (otpResult != null) { verificationCode = otpResult; }
            }
            else if (model.verifyByType == VerifyByTypeEnum.Email)
            {
                var otpResult = await _emailService.GetVerificationCode(model.Email);
                if (otpResult != null) { verificationCode = otpResult; }
            }


            if (string.IsNullOrEmpty(verificationCode))
            {
                res.Message = "otpError";
            }
            else
            {
                if (verificationCode != model.OtpCode)
                {
                    res.Message = "InvalidCode";
                }
                else
                {
                    
                    var userDto = new AppUser()
                    {
                        Email = model.Email == null ? "" : model.Email.ToString(),
                        NormalizedEmail = model.Email == null ? "" : model.Email.ToString().ToUpper(),
                        FirstName = model.FirstName == null ? "" : model.FirstName,
                        LastName = model.LastName == null ? "" : model.LastName,
                        AccountType = UserTypeEnum.Regular,
                        CreatedBy = "system",
                        CreatedOn = DateTime.Now.ToUniversalTime(),
                        ModifiedBy = "system",
                        ModifiedOn = DateTime.Now.ToUniversalTime(),
                        UserName = model.UserName,
                        NormalizedUserName = model.UserName.ToUpper(),
                        PhoneNumber = model.PhoneNumber.PhoneNumberNormal(),
                        PhoneNumberConfirmed = model.verifyByType == VerifyByTypeEnum.Sms ? true : false,
                        EmailConfirmed = model.verifyByType == VerifyByTypeEnum.Email ? true : false,
                    };

                    var createUserResult = await _userManager.CreateAsync(userDto, model.Password);
                    if (createUserResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(userDto, "User");
                        /*var token = await _userManager.GenerateEmailConfirmationTokenAsync(userDto);
                        var subject = "Verify Your Rentazon Account";
                        var websiteBaseUrl = AppSettings.Environment == EnvironmentTypeEnum.Development
                            ? "https://localhost:5274"
                            : AppSettings.WebsiteBaseUrl;
                        byte[] tokenGeneratedBytes = Encoding.UTF8.GetBytes(token);
                        var tokenEncoded = WebEncoders.Base64UrlEncode(tokenGeneratedBytes);
                        var hrefTarget = $"{websiteBaseUrl}/Registration/ConfirmEmail?userId={userDto.Id}&token={tokenEncoded}";
                        var rootPath = _webHostEnvironment.WebRootPath;
                        var htmlTemplatePath = Path.Combine(rootPath, "HtmlTemplate", "RegisterEmailVerification.html");
                        var template = System.IO.File.ReadAllText(htmlTemplatePath);
                        var body = template.Replace("@[FirstName]", userDto.FirstName)
                            .Replace("@[websiteUrl]", websiteBaseUrl)
                            .Replace("@[hrefTarget]", hrefTarget);
                        var emailResult = await _emailService.SendEmail(userDto.Email, userDto.FirstName, subject, body, userDto.Id);*/

                        await _signInManager.SignInAsync(userDto, isPersistent: true);

                        res.Status = ResultStatusEnum.Success;
                        res.Message = "User Created";
                    }


                }
            }
        }
        catch (Exception ex)
        {
            res.Status = ResultStatusEnum.Error;
            res.Message = ex.Message;
        }


        if (res.Status == ResultStatusEnum.Success)
        {
            return Ok(res);
        }
        return BadRequest(res);
    }

    [HttpPost(nameof(Otp))]
    [AllowAnonymous]
    public async Task<IActionResult> Otp(OtpViewModel model)
    {

        ResultViewModel res = new ResultViewModel()
        {
            Status = ResultStatusEnum.Error,
            Message = "The Verify type entered is wrong"
        };

        if (model.verifyByType == VerifyByTypeEnum.Sms)
        {
            if (!model.PhoneNumber.IsValidPhoneNumber())
            {
                res.Message = "The mobile number entered is wrong";
            }
            else
            {
                // check phone number duplicate
                var user = await _appUserRepository.FindListByCondition(x => x.PhoneNumber == model.PhoneNumber.PhoneNumberNormal());
                if (user.Count > 0)
                {
                    res.Message = "The mobile number is Exist";
                }
                else
                {
                    var result = await _smsService.SendOtpAsync(model.PhoneNumber);
                    if (result.MessageStatus == MessageStatusEnum.Success)
                    {
                        res.Status = ResultStatusEnum.Success;
                        res.Message = result.MessageText;
                    }
                    else
                    {
                        res.Message = result.MessageText;
                    }
                }
            }
        }
        else if (model.verifyByType == VerifyByTypeEnum.Email)
        {
            if (!model.Email.IsValidEmail())
            {
                res.Message = "The Email entered is wrong";
            }
            else
            {
                // check phone number duplicate
                var user = await _appUserRepository.FindListByCondition(x => x.Email == model.Email);
                if (user is null)
                {
                    res.Message = "The Email is Exist";
                }
                else
                {
                    var result = await _emailService.SendOtpAsync(model.Email);
                    if (result.MessageStatus == "Accepted")
                    {
                        res.Status = ResultStatusEnum.Success;
                        res.Message = result.MessageText;
                    }
                    else
                    {
                        res.Message = result.MessageText;
                    }
                }
            }
        }

        if (res.Status == ResultStatusEnum.Success)
        {
            return Ok(res);
        }
        return BadRequest(res);
    }

    [HttpPost(nameof(SignIn))]
    [AllowAnonymous]
    //[ValidateModelState]
    public async Task<IActionResult> SignIn([FromBody] LoginViewModel model)
    {

        ResultViewModel res = new ResultViewModel()
        {
            Status = ResultStatusEnum.Error,
            Message = "The SignIn type entered is wrong",
            MessageList = null
        };
        if (!ModelState.IsValid)
        {
            res.MessageList = ModelState.ToList();
            return BadRequest(res);
        }

        try
        {

            AppUser user = new AppUser();

            if (model.UserName.IsValidEmail())
            {
                user = await _appUserRepository.FindByCondition(x => x.Email == model.UserName);
            }
            else if (model.UserName.IsValidPhoneNumber())
            {
                user = await _appUserRepository.FindByCondition(x => x.PhoneNumber == model.UserName);
            }
            else if (model.UserName.IsValidUserName())
            {
                user = await _appUserRepository.FindByCondition(x => x.UserName == model.UserName);
            }
            else
            {
                res.Status = ResultStatusEnum.Error;
                res.Message = "Email, Phone Number and Username is not valid";
                goto returnSection;
            }

            if (user == null)
            {
                res.Status = ResultStatusEnum.Error;
                res.Message = "User Not Found";
                goto returnSection;
            }



            if (model.SignInType == SignInTypeEnum.Password)
            {
                var response = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, true, true);
                if (response.IsLockedOut)
                {
                    res.Status = ResultStatusEnum.Error;
                    res.Message = "User Locked";
                    goto returnSection;
                }
                if (response.Succeeded)
                {
                    var userManager = await _userManager.FindByNameAsync(user.UserName!);

                    if (userManager == null)
                    {
                        res.Status = ResultStatusEnum.Error;
                        res.Message = "User Not Found";
                        goto returnSection;
                    }

                    // Create claims for the user
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Id),
						//new Claim(ClaimTypes.NameIdentifier, user.Id)
					};


                    var roles = await _userManager.GetRolesAsync(userManager);

                    foreach (var role in roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }

                    // Create the JWT security token
                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AppSettings.JwtModel!.Key));
                    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                    var token = new JwtSecurityToken(
                        issuer: AppSettings.JwtModel.Issuer,
                        audience: AppSettings.JwtModel.Audience,
                        claims: claims,
                        expires: DateTime.Now.AddMonths(AppSettings.JwtModel.AccessTokenExpirationMinutes),
                        signingCredentials: creds);


                    res.Status = ResultStatusEnum.Success;
                    res.Message = "login was successfully";
                    res.MessageList = new
                    {
                        AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                        expiration = token.ValidTo
                    };
                    goto returnSection;
                }

                // login fail
                res.Status = ResultStatusEnum.Error;
                res.Message = "Invalid Username or password";
                goto returnSection;

            }
            else if (model.SignInType == SignInTypeEnum.OtpSms)
            {
                res.Status = ResultStatusEnum.Error;
                res.Message = "login with sms otp no access";
            }
            else if (model.SignInType == SignInTypeEnum.OtpEmail)
            {
                res.Status = ResultStatusEnum.Error;
                res.Message = "login with email otp no access";
            }

        }
        catch (Exception ex)
        {
            res.Status = ResultStatusEnum.Error;
            res.Message = ex.Message;
        }

    returnSection:
        if (res.Status == ResultStatusEnum.Success)
        {
            return Ok(res);
        }
        return BadRequest(res);
    }

}