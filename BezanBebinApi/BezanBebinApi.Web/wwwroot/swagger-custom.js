
    setTimeout(() => {
        const ui = SwaggerUIBundle({
            url: "/swagger/v1/swagger.json",
            dom_id: '#swagger-ui',
            deepLinking: true,
            presets: [
                SwaggerUIBundle.presets.apis,
                SwaggerUIStandalonePreset
            ],
            plugins: [
                SwaggerUIBundle.plugins.DownloadUrl
            ],
            layout: "StandaloneLayout"
        });

        // Add a login form to Swagger UI
        const authContainer = document.createElement('div');
        authContainer.innerHTML = `
            <form id="login-form" style="margin-bottom: 20px;">
                <button type="submit">Login</button>
            </form>
        `;

        const swaggerUiElement = document.getElementById('swagger-ui');
        if (swaggerUiElement) {
            swaggerUiElement.insertBefore(authContainer, swaggerUiElement.firstChild);
        }

        document.getElementById('login-form').addEventListener('submit', async (event) => {
            event.preventDefault();

            const username = "Admin"; // document.getElementById('username').value;
            const password = "Admin@12"; // document.getElementById('password').value;

            try {
                const response = await fetch('/api/v1/auth/SignIn', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ username, password })
                });

                if (!response.ok) {
                    throw new Error('Login failed');
                }

                const data = await response.json();
                const token = data.messageList.accessToken;

                ui.preauthorizeApiKey("Bearer", token);
                //alert('Login successful!');
            } catch (error) {
                console.error('Error logging in:', error);
                alert('Login failed');
            }
        });

        window.ui = ui;
    }, 1500); // Adjust the timeout as needed

