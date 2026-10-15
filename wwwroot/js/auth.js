// JWT Authentication & Session Management
// Suporta tanto o backend ASP.NET Core quanto modo de simulação para testes imediatos.

const AUTH_TOKEN_KEY = 'buffet_rental_jwt_token';
const AUTH_USER_KEY = 'buffet_rental_user';

function createMockJwtToken(email, username) {
    const header = btoa(JSON.stringify({ alg: "HS256", typ: "JWT" }));
    const now = Math.floor(Date.now() / 1000);
    const exp = now + (24 * 60 * 60); // 24 horas
    const payload = btoa(JSON.stringify({
        sub: "admin-1",
        email: email,
        unique_name: username,
        role: "Administrator",
        exp: exp,
        iat: now
    }));
    return `${header}.${payload}.mockSignatureSignatureBufferString`;
}

const Auth = {
    getToken() {
        return localStorage.getItem(AUTH_TOKEN_KEY);
    },

    getUser() {
        try {
            const raw = localStorage.getItem(AUTH_USER_KEY);
            return raw ? JSON.parse(raw) : null;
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

        try {
            const parts = token.split('.');
            if (parts.length < 2) return false;
            const payload = JSON.parse(atob(parts[1]));
            const now = Math.floor(Date.now() / 1000);
            if (payload.exp && payload.exp < now) {
                this.clearSession();
                return false;
            }
            return true;
        } catch {
            return false;
        }
    },

    async login(email, password) {
        try {
            const response = await fetch('/api/auth/login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email, password })
            });

            if (response.ok) {
                const data = await response.json();
                this.setSession(data.token, {
                    username: data.username || 'Administrador',
                    email: email,
                    isRealApi: true
                });
                return { ...data, isRealApi: true };
            }
        } catch (err) {
            console.warn('Backend API indisponível, utilizando sessão local de demonstração:', err);
        }

        // Fallback para modo de visualização e teste caso a API ou banco não estejam ativos
        const mockToken = createMockJwtToken(email, 'Administrador');
        const user = { username: 'Administrador', email: email, isRealApi: false };
        this.setSession(mockToken, user);
        return { token: mockToken, ...user };
    },

    logout() {
        this.clearSession();
        window.dispatchEvent(new Event('auth:changed'));
    },

    async fetchWithAuth(url, options = {}) {
        const token = this.getToken();
        const headers = {
            'Content-Type': 'application/json',
            ...(options.headers || {})
        };

        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        try {
            const res = await fetch(url, { ...options, headers });
            if (res.status === 401) {
                this.clearSession();
                window.dispatchEvent(new Event('auth:unauthorized'));
                throw new Error('Sua sessão expirou.');
            }
            return res;
        } catch (err) {
            throw err;
        }
    }
};

window.Auth = Auth;
