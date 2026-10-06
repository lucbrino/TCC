// JWT Authentication Management for Frontend Web Platform

const AUTH_TOKEN_KEY = 'buffet_rental_jwt_token';
const AUTH_USER_KEY = 'buffet_rental_user';

const Auth = {
    getToken() {
        return localStorage.getItem(AUTH_TOKEN_KEY);
    },

    getUser() {
        try {
            const rawUserData = localStorage.getItem(AUTH_USER_KEY);
            return rawUserData ? JSON.parse(rawUserData) : null;
        } catch {
            return null;
        }
    },

    setSession(token, user) {
        localStorage.setItem(AUTH_TOKEN_KEY, token);
        if (user) {
            localStorage.setItem(AUTH_USER_KEY, JSON.stringify(user));
        }
    },

    clearSession() {
        localStorage.removeItem(AUTH_TOKEN_KEY);
        localStorage.removeItem(AUTH_USER_KEY);
    },

    isAuthenticated() {
        const token = this.getToken();
        if (!token) return false;

        // Verify if the JWT token is not expired in the base64 payload
        try {
            const payloadBase64 = token.split('.')[1];
            const decodedPayloadJson = atob(payloadBase64);
            const parsedPayload = JSON.parse(decodedPayloadJson);
            const currentTimestampInSeconds = Math.floor(Date.now() / 1000);

            if (parsedPayload.exp && parsedPayload.exp < currentTimestampInSeconds) {
                this.clearSession();
                return false;
            }
            return true;
        } catch {
            return false;
        }
    },

    async login(emailAddress, password) {
        const response = await fetch('/api/auth/login', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ email: emailAddress, password: password })
        });

        const loginResponseData = await response.json();

        if (!response.ok) {
            throw new Error(loginResponseData.message || 'Falha ao autenticar.');
        }

        this.setSession(loginResponseData.token, {
            username: loginResponseData.username || 'Administrador',
            email: emailAddress
        });

        return loginResponseData;
    },

    logout() {
        this.clearSession();
        window.dispatchEvent(new Event('auth:changed'));
    },

    // Authorized request wrapper with automatic JWT Bearer header injection
    async fetchWithAuth(requestUrl, requestOptions = {}) {
        const token = this.getToken();
        const requestHeaders = {
            'Content-Type': 'application/json',
            ...(requestOptions.headers || {})
        };

        if (token) {
            requestHeaders['Authorization'] = `Bearer ${token}`;
        }

        const apiResponse = await fetch(requestUrl, {
            ...requestOptions,
            headers: requestHeaders
        });

        if (apiResponse.status === 401) {
            this.clearSession();
            window.dispatchEvent(new Event('auth:unauthorized'));
            throw new Error('Sua sessão expirou. Faça login novamente.');
        }

        return apiResponse;
    }
};

window.Auth = Auth;
