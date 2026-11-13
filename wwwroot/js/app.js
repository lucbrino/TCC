/**
 * Empório das Festas — Sistema de Gestão e Locação de Itens para Buffet e Eventos
 * Lógica Completa da Plataforma SPA:
 * - Autenticação JWT com fallback de teste
 * - Dashboard com métricas em tempo real
 * - Gestão de Clientes (PF/PJ, Máscaras e ViaCEP)
 * - Gestão de Acervo de Itens (Categorias e Estoque)
 * - Elaboração Interativa de Orçamentos com cálculo dinâmico de diárias
 * - Módulo de Faturamento e Geração de Contrato A4 para Impressão
 */

document.addEventListener('DOMContentLoaded', () => {
    App.init();
});

const App = {
    // Estado Central da Aplicação
    state: {
        clients: [],
        items: [],
        quotes: [],
        invoices: [],
        currentQuoteItems: [],
        activeTab: 'tabDashboard',
        clientType: 'PF'
    },

    init() {
        this.loadInitialData();
        this.setupAuth();
        this.setupNavigation();
        this.setupMasks();
        this.setupModals();
        this.setupClientsModule();
        this.setupItemsModule();
        this.setupQuotesModule();
        this.setupInvoicesModule();
        this.renderAll();
    },

    // =========================================================================
    // 1. CARREGAMENTO & DADOS DE DEMONSTRAÇÃO (SEED DATA)
    // =========================================================================
    loadInitialData() {
        // Carrega dados persistidos do localStorage. Se não houver dados salvos,
        // inicia com arrays vazios — o usuário começa do zero sem dados fictícios.
        // Para fins de demonstração, use o botão "Restaurar Dados de Demo".
        this.state.clients  = JSON.parse(localStorage.getItem('buffet_clients')  || '[]');
        this.state.items    = JSON.parse(localStorage.getItem('buffet_items')    || '[]');
        this.state.quotes   = JSON.parse(localStorage.getItem('buffet_quotes')   || '[]');
        this.state.invoices = JSON.parse(localStorage.getItem('buffet_invoices') || '[]');
    },

    saveState() {
        localStorage.setItem('buffet_clients', JSON.stringify(this.state.clients));
        localStorage.setItem('buffet_items', JSON.stringify(this.state.items));
        localStorage.setItem('buffet_quotes', JSON.stringify(this.state.quotes));
        localStorage.setItem('buffet_invoices', JSON.stringify(this.state.invoices));
    },

    resetDemoData(notify = true) {
        this.state.clients = [
            {
                id: 1,
                tipo: 'PF',
                nome: 'Maria Fernanda Silva',
                documento: '284.912.843-02',
                dataNascimento: '1988-06-14',
                email: 'maria.fernanda@exemplo.com',
                celular: '(11) 98765-4321',
                cep: '01310-100',
                logradouro: 'Avenida Paulista',
                numero: '1200',
                complemento: 'Apto 84',
                cidade: 'São Paulo',
                estado: 'SP',
                observacao: 'Cliente VIP — Cerimônia de Bodas de Prata.',
                createdAt: '2026-09-10'
            },
            {
                id: 2,
                tipo: 'PJ',
                nome: 'Buffet & Cerimonial Requinte Ltda',
                documento: '14.829.102/0001-88',
                dataNascimento: '2015-03-22',
                email: 'contato@requintebuffet.com.br',
                celular: '(11) 99123-8899',
                cep: '04571-010',
                logradouro: 'Rua Funchal',
                numero: '418',
                complemento: 'Conjunto 502',
                cidade: 'São Paulo',
                estado: 'SP',
                observacao: 'Parceiro corporativo regular. Desconto padrão de 5%.',
                createdAt: '2026-08-15'
            },
            {
                id: 3,
                tipo: 'PF',
                nome: 'Carlos Eduardo Oliveira',
                documento: '319.458.201-77',
                dataNascimento: '1992-11-04',
                email: 'carlos.eduardo@email.com',
                celular: '(19) 98112-3344',
                cep: '13010-001',
                logradouro: 'Rua Barão de Jaguara',
                numero: '750',
                complemento: '',
                cidade: 'Campinas',
                estado: 'SP',
                observacao: 'Jantar comemorativo de noivado.',
                createdAt: '2026-09-28'
            },
            {
                id: 4,
                tipo: 'PJ',
                nome: 'Elegance Eventos & Produções',
                documento: '32.109.845/0001-40',
                dataNascimento: '2019-07-10',
                email: 'financeiro@eleganceeventos.com',
                celular: '(11) 97654-1234',
                cep: '01414-001',
                logradouro: 'Rua Haddock Lobo',
                numero: '1307',
                complemento: '8º Andar',
                cidade: 'São Paulo',
                estado: 'SP',
                observacao: 'Organização de conferências e congressos.',
                createdAt: '2026-10-02'
            }
        ];

        this.state.items = [
            {
                id: 1,
                codigo: 'LOU-001',
                nome: 'Prato Raso Porcelana Branca Oxford 27cm',
                categoria: 'Louças & Pratos',
                estoqueTotal: 300,
                alugado: 80,
                valorDiaria: 3.80,
                descricao: 'Porcelana nobre de alta resistência, acabamento liso e borda elegante.'
            },
            {
                id: 2,
                codigo: 'TAC-001',
                nome: 'Taça de Cristal Bordeaux para Vinho Tinto 580ml',
                categoria: 'Taças & Copos',
                estoqueTotal: 250,
                alugado: 90,
                valorDiaria: 4.50,
                descricao: 'Cristal com titânio, transparência perfeita e haste afinada.'
            },
            {
                id: 3,
                codigo: 'TAC-002',
                nome: 'Taça Flûte de Cristal para Espumante 210ml',
                categoria: 'Taças & Copos',
                estoqueTotal: 280,
                alugado: 60,
                valorDiaria: 4.20,
                descricao: 'Design alto que valoriza a perlage do espumante.'
            },
            {
                id: 4,
                codigo: 'TAL-001',
                nome: 'Faqueiro Inox Wolff Linha Versailles (Garfo/Faca/Colher)',
                categoria: 'Talheres',
                estoqueTotal: 400,
                alugado: 120,
                valorDiaria: 2.90,
                descricao: 'Aço inox 18/10 com polimento espelhado premium.'
            },
            {
                id: 5,
                codigo: 'REC-001',
                nome: 'Réchaud Retangular Inox 9L com Banho-Maria e Fogareiro',
                categoria: 'Réchauds & Prataria',
                estoqueTotal: 20,
                alugado: 6,
                valorDiaria: 65.00,
                descricao: 'Aço inox escovado, tampa basculante e cubas GN 1/1.'
            },
            {
                id: 6,
                codigo: 'TOA-001',
                nome: 'Toalha Jacquard Branca Redonda 3,00m',
                categoria: 'Toalhas & Tecidos',
                estoqueTotal: 50,
                alugado: 15,
                valorDiaria: 28.00,
                descricao: 'Tecido adamascado floral sutil, caimento impecável para mesas de 8 a 10 lugares.'
            },
            {
                id: 7,
                codigo: 'TOA-002',
                nome: 'Guardanapo de Tecido Linhão Fendi 45x45cm',
                categoria: 'Toalhas & Tecidos',
                estoqueTotal: 350,
                alugado: 90,
                valorDiaria: 2.20,
                descricao: 'Ponto ajour refinado, textura natural e toque macio.'
            },
            {
                id: 8,
                codigo: 'MOB-001',
                nome: 'Cadeira Tiffany Cristal em Policarbonato',
                categoria: 'Mobiliário',
                estoqueTotal: 180,
                alugado: 40,
                valorDiaria: 16.00,
                descricao: 'Monobloco injetado sem emendas, suporta até 180kg, acompanha almofada branca.'
            }
        ];

        this.state.quotes = [
            {
                id: 101,
                numero: 'ORC-2026-001',
                clienteId: 1,
                clienteNome: 'Maria Fernanda Silva',
                evento: 'Bodas de Prata — Espaço Gardens',
                dataInicio: '2026-10-24',
                dataFim: '2026-10-26',
                dias: 2,
                itens: [
                    { itemId: 1, nome: 'Prato Raso Porcelana Branca', valorDiaria: 3.80, qtd: 80, subtotal: 608.00 },
                    { itemId: 2, nome: 'Taça Cristal Bordeaux Vinho Tinto', valorDiaria: 4.50, qtd: 80, subtotal: 720.00 },
                    { itemId: 4, nome: 'Faqueiro Inox Wolff Linha Versailles', valorDiaria: 2.90, qtd: 80, subtotal: 464.00 }
                ],
                frete: 120.00,
                desconto: 50.00,
                total: 1862.00,
                status: 'Approved', // Pending, Approved, Invoiced, Rejected
                createdAt: '2026-10-10'
            },
            {
                id: 102,
                numero: 'ORC-2026-002',
                clienteId: 2,
                clienteNome: 'Buffet & Cerimonial Requinte Ltda',
                evento: 'Gala Anual de Premiação Tecnológica',
                dataInicio: '2026-11-05',
                dataFim: '2026-11-07',
                dias: 2,
                itens: [
                    { itemId: 5, nome: 'Réchaud Retangular Inox 9L', valorDiaria: 65.00, qtd: 4, subtotal: 520.00 },
                    { itemId: 3, nome: 'Taça Flûte de Cristal Espumante', valorDiaria: 4.20, qtd: 150, subtotal: 1260.00 },
                    { itemId: 6, nome: 'Toalha Jacquard Branca Redonda', valorDiaria: 28.00, qtd: 12, subtotal: 672.00 }
                ],
                frete: 180.00,
                desconto: 100.00,
                total: 2532.00,
                status: 'Invoiced',
                createdAt: '2026-10-12'
            },
            {
                id: 103,
                numero: 'ORC-2026-003',
                clienteId: 3,
                clienteNome: 'Carlos Eduardo Oliveira',
                evento: 'Jantar Íntimo de Noivado',
                dataInicio: '2026-10-31',
                dataFim: '2026-11-01',
                dias: 1,
                itens: [
                    { itemId: 2, nome: 'Taça Cristal Bordeaux Vinho Tinto', valorDiaria: 4.50, qtd: 24, subtotal: 108.00 },
                    { itemId: 7, nome: 'Guardanapo Linhão Fendi', valorDiaria: 2.20, qtd: 24, subtotal: 52.80 }
                ],
                frete: 45.00,
                desconto: 0.00,
                total: 205.80,
                status: 'Pending',
                createdAt: '2026-10-14'
            }
        ];

        this.state.invoices = [
            {
                id: 201,
                numero: 'FAT-2026-089',
                orcamentoId: 102,
                orcamentoNumero: 'ORC-2026-002',
                clienteId: 2,
                clienteNome: 'Buffet & Cerimonial Requinte Ltda',
                dataEmissao: '2026-10-12',
                dataVencimento: '2026-11-04',
                valorTotal: 2532.00,
                status: 'Paid', // Open, Paid, Cancelled
                condicaoPagamento: 'À vista via PIX ou Boleto Bancário 5 dias antes da entrega.'
            }
        ];

        this.saveState();
        if (notify) {
            this.showToast('Dados de demonstração restaurados com sucesso.', 'success');
            this.renderAll();
        }
    },

    // =========================================================================
    // 2. CONTROLE DE AUTENTICAÇÃO E SESSÃO
    // =========================================================================
    setupAuth() {
        const loginForm = document.getElementById('loginForm');
        const btnLogout = document.getElementById('btnLogout');
        const authWrapper = document.getElementById('authWrapper');
        const dashboardWrapper = document.getElementById('dashboardWrapper');
        const navUserDisplay = document.getElementById('navUserDisplay');

        const updateAuthView = () => {
            if (Auth.isAuthenticated()) {
                authWrapper.style.display = 'none';
                dashboardWrapper.style.display = 'flex';
                const user = Auth.getUser();
                if (user && navUserDisplay) {
                    navUserDisplay.textContent = user.username || 'Administrador';
                }
            } else {
                authWrapper.style.display = 'flex';
                dashboardWrapper.style.display = 'none';
            }
        };

        if (loginForm) {
            loginForm.addEventListener('submit', async (e) => {
                e.preventDefault();
                const email = document.getElementById('loginEmail').value.trim();
                const pass = document.getElementById('loginPassword').value;

                try {
                    const res = await Auth.login(email, pass);
                    this.showToast('Sessão iniciada com sucesso!', 'success');
                    updateAuthView();
                    this.renderAll();
                } catch (err) {
                    this.showToast(err.message || 'Erro ao autenticar', 'danger');
                }
            });
        }

        if (btnLogout) {
            btnLogout.addEventListener('click', () => {
                Auth.logout();
                this.showToast('Você saiu da plataforma.', 'success');
            });
        }

        window.addEventListener('auth:changed', updateAuthView);
        updateAuthView();
    },

    // =========================================================================
    // 3. NAVEGAÇÃO POR ABAS (TABS)
    // =========================================================================
    setupNavigation() {
        const tabBtns = document.querySelectorAll('.nav-tab-btn');
        const tabPanes = document.querySelectorAll('.tab-pane');

        tabBtns.forEach(btn => {
            btn.addEventListener('click', (e) => {
                e.preventDefault();
                const targetTab = btn.getAttribute('data-tab');
                this.switchTab(targetTab);
            });
        });

        // Atalhos de Dashboard
        document.getElementById('btnGoToQuotes')?.addEventListener('click', () => this.switchTab('tabOrcamentos'));
        document.getElementById('btnGoToItems')?.addEventListener('click', () => this.switchTab('tabItens'));
        document.getElementById('btnQuickNewQuote')?.addEventListener('click', () => {
            this.switchTab('tabOrcamentos');
            this.openQuoteModal();
        });
        document.getElementById('btnResetDemoData')?.addEventListener('click', () => this.resetDemoData(true));
    },

    switchTab(tabId) {
        this.state.activeTab = tabId;

        document.querySelectorAll('.nav-tab-btn').forEach(b => {
            b.classList.toggle('active', b.getAttribute('data-tab') === tabId);
        });

        document.querySelectorAll('.tab-pane').forEach(p => {
            if (p.id === tabId) {
                p.style.display = 'block';
                p.classList.add('active');
            } else {
                p.style.display = 'none';
                p.classList.remove('active');
            }
        });

        // Re-renderizar módulo atual
        if (tabId === 'tabDashboard') this.renderDashboard();
        if (tabId === 'tabClientes') this.renderClients();
        if (tabId === 'tabItens') this.renderItems();
        if (tabId === 'tabOrcamentos') this.renderQuotes();
        if (tabId === 'tabFaturamento') this.renderInvoices();
    },

    // =========================================================================
    // 4. MÁSCARAS & BUSCA DE CEP (VIACEP)
    // =========================================================================
    setupMasks() {
        const docInput = document.getElementById('clientDocumento');
        const telInput = document.getElementById('clientCelular');
        const cepInput = document.getElementById('clientCep');

        if (docInput) {
            docInput.addEventListener('input', (e) => {
                let v = e.target.value.replace(/\D/g, '');
                if (this.state.clientType === 'PF') {
                    // CPF: 000.000.000-00
                    v = v.substring(0, 11);
                    v = v.replace(/(\d{3})(\d)/, '$1.$2');
                    v = v.replace(/(\d{3})(\d)/, '$1.$2');
                    v = v.replace(/(\d{3})(\d{1,2})$/, '$1-$2');
                } else {
                    // CNPJ: 00.000.000/0000-00
                    v = v.substring(0, 14);
                    v = v.replace(/^(\d{2})(\d)/, '$1.$2');
                    v = v.replace(/^(\d{2})\.(\d{3})(\d)/, '$1.$2.$3');
                    v = v.replace(/\.(\d{3})(\d)/, '.$1/$2');
                    v = v.replace(/(\d{4})(\d)/, '$1-$2');
                }
                e.target.value = v;
            });
        }

        if (telInput) {
            telInput.addEventListener('input', (e) => {
                let v = e.target.value.replace(/\D/g, '').substring(0, 11);
                if (v.length > 10) {
                    v = v.replace(/^(\d{2})(\d{5})(\d{4})/, '($1) $2-$3');
                } else if (v.length > 5) {
                    v = v.replace(/^(\d{2})(\d{4})(\d{0,4})/, '($1) $2-$3');
                } else if (v.length > 2) {
                    v = v.replace(/^(\d{2})(\d{0,5})/, '($1) $2');
                }
                e.target.value = v;
            });
        }

        if (cepInput) {
            cepInput.addEventListener('input', (e) => {
                let v = e.target.value.replace(/\D/g, '').substring(0, 8);
                if (v.length > 5) v = v.replace(/^(\d{5})(\d)/, '$1-$2');
                e.target.value = v;

                const clean = v.replace(/\D/g, '');
                if (clean.length === 8 && clean !== this._lastCep) {
                    this._lastCep = clean;
                    this.lookupCep(clean);
                }
            });

            cepInput.addEventListener('blur', (e) => {
                const clean = e.target.value.replace(/\D/g, '');
                if (clean.length === 8 && !document.getElementById('clientCidade')?.value) {
                    this.lookupCep(clean);
                }
            });
        }

        // Máscaras Monetárias (Duas casas decimais em tempo real)
        this.maskCurrency(document.getElementById('quoteFrete'), () => this.calculateQuoteSummary());
        this.maskCurrency(document.getElementById('quoteDesconto'), () => this.calculateQuoteSummary());
        this.maskCurrency(document.getElementById('itemValorDiaria'));
    },

    async lookupCep(rawCep) {
        const cep = (rawCep || '').replace(/\D/g, '');
        if (cep.length !== 8) return;

        try {
            // Consulta ViaCEP
            const res = await fetch(`https://viacep.com.br/ws/${cep}/json/`).catch(() => null);
            const data = res && res.ok ? await res.json() : null;

            if (data && !data.erro) {
                this.fillAddressFields(data.logradouro, data.localidade, data.uf);
                return;
            }

            // Contingência BrasilAPI caso ViaCEP esteja instável ou retorne erro
            const fallbackRes = await fetch(`https://brasilapi.com.br/api/cep/v1/${cep}`).catch(() => null);
            const fallbackData = fallbackRes && fallbackRes.ok ? await fallbackRes.json() : null;

            if (fallbackData && !fallbackData.errors) {
                this.fillAddressFields(fallbackData.street, fallbackData.city, fallbackData.state);
                return;
            }

            this.showToast('CEP não localizado.', 'warning');
        } catch (err) {
            console.warn('Erro ao consultar CEP:', err);
        }
    },

    fillAddressFields(logradouro = '', cidade = '', estado = '') {
        document.getElementById('clientLogradouro').value = logradouro || '';
        document.getElementById('clientCidade').value = cidade || '';
        document.getElementById('clientEstado').value = (estado || '').toUpperCase();

        this.showToast('Endereço preenchido automaticamente via CEP!', 'success');

        const nextFocus = logradouro ? 'clientNumero' : 'clientLogradouro';
        document.getElementById(nextFocus)?.focus();
    },

    // =========================================================================
    // 5. GERENCIAMENTO DE MODAIS
    // =========================================================================
    setupModals() {
        document.querySelectorAll('[data-close-modal]').forEach(btn => {
            btn.addEventListener('click', () => {
                const modalId = btn.getAttribute('data-close-modal');
                this.closeModal(modalId);
            });
        });

        // Fechar ao clicar fora
        document.querySelectorAll('.modal-backdrop').forEach(modal => {
            modal.addEventListener('click', (e) => {
                if (e.target === modal) {
                    this.closeModal(modal.id);
                }
            });
        });

        // Botão de Impressão do Contrato
        document.getElementById('btnPrintContract')?.addEventListener('click', () => {
            document.body.classList.add('printing-contract');
            window.print();
        });

        window.addEventListener('afterprint', () => {
            document.body.classList.remove('printing-contract');
        });
    },

    openModal(modalId) {
        const modal = document.getElementById(modalId);
        if (modal) {
            modal.classList.add('open');
            modal.setAttribute('aria-hidden', 'false');
            if (modalId === 'modalContract') {
                document.body.classList.add('modal-contract-open');
            }
        }
    },

    closeModal(modalId) {
        const modal = document.getElementById(modalId);
        if (modal) {
            modal.classList.remove('open');
            modal.setAttribute('aria-hidden', 'true');
            if (modalId === 'modalContract') {
                document.body.classList.remove('modal-contract-open');
                document.body.classList.remove('printing-contract');
            }
        }
    },

    // =========================================================================
    // 6. MÓDULO DE CLIENTES
    // =========================================================================
    setupClientsModule() {
        const btnNew = document.getElementById('btnOpenNewClientModal');
        const form = document.getElementById('formClient');
        const togglePf = document.getElementById('toggleClientPf');
        const togglePj = document.getElementById('toggleClientPj');
        const searchInput = document.getElementById('inputClientSearch');

        btnNew?.addEventListener('click', () => this.openClientModal());

        togglePf?.addEventListener('click', () => this.setClientType('PF'));
        togglePj?.addEventListener('click', () => this.setClientType('PJ'));

        form?.addEventListener('submit', (e) => {
            e.preventDefault();
            this.saveClientForm();
        });

        searchInput?.addEventListener('input', () => this.renderClients());

        document.querySelectorAll('[data-client-filter]').forEach(b => {
            b.addEventListener('click', () => {
                document.querySelectorAll('[data-client-filter]').forEach(x => x.classList.remove('active'));
                b.classList.add('active');
                this.renderClients();
            });
        });
    },

    setClientType(type) {
        this.state.clientType = type;
        const togglePf = document.getElementById('toggleClientPf');
        const togglePj = document.getElementById('toggleClientPj');
        const labelNome = document.getElementById('labelClientNome');
        const labelDoc = document.getElementById('labelClientDocumento');
        const labelData = document.getElementById('labelClientDataNascimento');
        const docInput = document.getElementById('clientDocumento');

        if (type === 'PF') {
            togglePf.classList.add('active');
            togglePj.classList.remove('active');
            labelNome.innerHTML = 'Nome Completo <span class="req">*</span>';
            labelDoc.innerHTML = 'CPF <span class="req">*</span>';
            labelData.innerHTML = 'Data de Nascimento <span class="req">*</span>';
            docInput.placeholder = '000.000.000-00';
        } else {
            togglePj.classList.add('active');
            togglePf.classList.remove('active');
            labelNome.innerHTML = 'Razão Social / Nome Fantasia <span class="req">*</span>';
            labelDoc.innerHTML = 'CNPJ <span class="req">*</span>';
            labelData.innerHTML = 'Data de Fundação <span class="req">*</span>';
            docInput.placeholder = '00.000.000/0000-00';
        }
        docInput.value = '';
    },

    openClientModal(clientId = null) {
        const form = document.getElementById('formClient');
        form.reset();
        document.getElementById('clientFormId').value = '';
        document.getElementById('modalClientTitle').textContent = 'Novo Cliente';
        this._lastCep = '';

        if (clientId) {
            const client = this.state.clients.find(c => c.id === clientId);
            if (client) {
                this._lastCep = (client.cep || '').replace(/\D/g, '');
                document.getElementById('clientFormId').value = client.id;
                document.getElementById('modalClientTitle').textContent = 'Editar Cliente';
                this.setClientType(client.tipo || 'PF');
                document.getElementById('clientNome').value = client.nome;
                document.getElementById('clientDocumento').value = client.documento;
                document.getElementById('clientDataNascimento').value = client.dataNascimento;
                document.getElementById('clientEmail').value = client.email;
                document.getElementById('clientCelular').value = client.celular;
                document.getElementById('clientCep').value = client.cep;
                document.getElementById('clientLogradouro').value = client.logradouro;
                document.getElementById('clientNumero').value = client.numero;
                document.getElementById('clientComplemento').value = client.complemento || '';
                document.getElementById('clientCidade').value = client.cidade;
                document.getElementById('clientEstado').value = client.estado;
                document.getElementById('clientObservacao').value = client.observacao || '';
            }
        } else {
            this.setClientType('PF');
        }

        this.openModal('modalClient');
    },

    saveClientForm() {
        const idVal = document.getElementById('clientFormId').value;
        const isEdit = !!idVal;

        const clientData = {
            id: isEdit ? parseInt(idVal) : Date.now(),
            tipo: this.state.clientType,
            nome: document.getElementById('clientNome').value.trim(),
            documento: document.getElementById('clientDocumento').value.trim(),
            dataNascimento: document.getElementById('clientDataNascimento').value,
            email: document.getElementById('clientEmail').value.trim(),
            celular: document.getElementById('clientCelular').value.trim(),
            cep: document.getElementById('clientCep').value.trim(),
            logradouro: document.getElementById('clientLogradouro').value.trim(),
            numero: document.getElementById('clientNumero').value.trim(),
            complemento: document.getElementById('clientComplemento').value.trim(),
            cidade: document.getElementById('clientCidade').value.trim(),
            estado: document.getElementById('clientEstado').value.trim().toUpperCase(),
            observacao: document.getElementById('clientObservacao').value.trim(),
            createdAt: isEdit ? undefined : new Date().toISOString().split('T')[0]
        };

        if (isEdit) {
            const idx = this.state.clients.findIndex(c => c.id === clientData.id);
            if (idx !== -1) {
                this.state.clients[idx] = { ...this.state.clients[idx], ...clientData };
            }
            this.showToast('Cliente atualizado com sucesso!', 'success');
        } else {
            this.state.clients.unshift(clientData);
            this.showToast('Novo cliente cadastrado!', 'success');
        }

        this.saveState();
        this.closeModal('modalClient');
        this.renderClients();
        this.renderDashboard();
    },

    deleteClient(id) {
        const linkedQuotes = this.state.quotes.filter(q => q.clienteId === id);
        if (linkedQuotes.length > 0) {
            const count = linkedQuotes.length;
            this.showToast(`Não é possível excluir: este cliente possui ${count} ${count === 1 ? 'orçamento vinculado' : 'orçamentos vinculados'}.`, 'danger');
            return;
        }

        const client = this.state.clients.find(c => c.id === id);
        const nome = client ? client.nome : 'este cliente';

        if (confirm(`Deseja realmente remover o cliente "${nome}"?`)) {
            this.state.clients = this.state.clients.filter(c => c.id !== id);
            this.saveState();
            this.showToast('Cliente removido com sucesso.', 'success');
            this.renderClients();
            this.renderDashboard();
        }
    },

    renderClients() {
        const tbody = document.getElementById('clientsTableBody');
        if (!tbody) return;

        const term = document.getElementById('inputClientSearch')?.value.toLowerCase().trim() || '';
        const cleanTerm = term.replace(/\D/g, '');
        const activeFilter = document.querySelector('[data-client-filter].active')?.getAttribute('data-client-filter') || 'all';

        let list = this.state.clients.filter(c => {
            if (activeFilter === 'pf' && c.tipo !== 'PF') return false;
            if (activeFilter === 'pj' && c.tipo !== 'PJ') return false;

            if (!term) return true;

            const cleanDoc = c.documento ? c.documento.replace(/\D/g, '') : '';
            const matchesNome = c.nome && c.nome.toLowerCase().includes(term);
            const matchesDoc = (c.documento && c.documento.includes(term)) ||
                               (cleanTerm.length > 0 && cleanDoc.includes(cleanTerm));

            return matchesNome || matchesDoc;
        });

        if (list.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="6" class="text-center text-muted" style="padding: 24px;">
                        Nenhum cliente encontrado com os critérios de busca.
                    </td>
                </tr>
            `;
            return;
        }

        tbody.innerHTML = list.map(c => {
            const quotesCount = this.state.quotes.filter(q => q.clienteId === c.id).length;
            return `
                <tr>
                    <td>
                        <div class="table-cell-title">${this.escape(c.nome)}</div>
                        <div class="table-cell-sub">${c.observacao ? this.escape(c.observacao) : 'Sem observações adicionais'}</div>
                    </td>
                    <td>
                        ${this.getClientTypeBadge(c.tipo)}
                        <span class="badge-doc" style="margin-left: 4px;">${this.escape(c.documento)}</span>
                    </td>
                    <td>
                        <div>${this.escape(c.celular)}</div>
                        <div class="table-cell-sub">${this.escape(c.email)}</div>
                    </td>
                    <td>
                        <div>${this.escape(c.cidade)} - ${this.escape(c.estado)}</div>
                        <div class="table-cell-sub">${this.escape(c.logradouro)}, ${this.escape(c.numero)}</div>
                    </td>
                    <td>
                        <span class="badge badge-draft">${quotesCount} ${quotesCount === 1 ? 'orçamento' : 'orçamentos'}</span>
                    </td>
                    <td style="text-align: right;">
                        <div class="table-actions">
                            <button class="btn btn-secondary btn-sm" onclick="App.createQuoteForClient(${c.id})" title="Novo Orçamento para este Cliente">
                                + Orçamento
                            </button>
                            <button class="btn btn-outline btn-sm" onclick="App.openClientModal(${c.id})" title="Editar">
                                Editar
                            </button>
                            <button class="btn btn-danger btn-sm" onclick="App.deleteClient(${c.id})" title="Excluir">
                                ✕
                            </button>
                        </div>
                    </td>
                </tr>
            `;
        }).join('');
    },

    createQuoteForClient(clientId) {
        this.switchTab('tabOrcamentos');
        this.openQuoteModal(null, clientId);
    },

    // =========================================================================
    // 7. MÓDULO DE ITENS DE ACERVO
    // =========================================================================
    setupItemsModule() {
        const btnNew = document.getElementById('btnOpenNewItemModal');
        const form = document.getElementById('formItem');
        const searchInput = document.getElementById('inputItemSearch');

        btnNew?.addEventListener('click', () => this.openItemModal());

        form?.addEventListener('submit', (e) => {
            e.preventDefault();
            this.saveItemForm();
        });

        searchInput?.addEventListener('input', () => this.renderItems());

        document.querySelectorAll('#itemCategoryFilters button').forEach(b => {
            b.addEventListener('click', () => {
                document.querySelectorAll('#itemCategoryFilters button').forEach(x => x.classList.remove('active'));
                b.classList.add('active');
                this.renderItems();
            });
        });

        // Selecionar ao focar para facilitar substituição de quantidade
        document.getElementById('itemEstoqueTotal')?.addEventListener('focus', (e) => e.target.select());
    },

    getNextItemCode(categoria) {
        const prefixMap = {
            'Louças & Pratos': 'LOU',
            'Taças & Copos': 'TAC',
            'Talheres': 'TAL',
            'Réchauds & Prataria': 'REC',
            'Toalhas & Tecidos': 'TOA',
            'Mobiliário': 'MOB'
        };

        const prefix = prefixMap[categoria] || (categoria ? categoria.substring(0, 3).toUpperCase() : 'ITE');

        let maxSeq = 0;
        this.state.items.forEach(it => {
            if (!it.codigo) return;
            const match = it.codigo.match(new RegExp(`^${prefix}-(\\d+)$`, 'i'));
            if (match) {
                const seq = parseInt(match[1], 10);
                if (seq > maxSeq) maxSeq = seq;
            }
        });

        const nextSeq = maxSeq + 1;
        return `${prefix}-${String(nextSeq).padStart(3, '0')}`;
    },

    openItemModal(itemId = null) {
        const form = document.getElementById('formItem');
        form.reset();
        document.getElementById('itemFormId').value = '';

        if (itemId) {
            const item = this.state.items.find(i => i.id === itemId);
            if (item) {
                document.getElementById('itemFormId').value = item.id;
                document.getElementById('modalItemTitle').textContent = `Editar Item — ${item.codigo}`;
                document.getElementById('itemCategoria').value = item.categoria;
                document.getElementById('itemNome').value = item.nome;
                document.getElementById('itemEstoqueTotal').value = item.estoqueTotal;
                document.getElementById('itemValorDiaria').value = this.formatCurrency(item.valorDiaria);
                document.getElementById('itemDescricaoDetalhada').value = item.descricao || '';
            }
        } else {
            document.getElementById('modalItemTitle').textContent = 'Novo Item de Acervo';
        }

        this.openModal('modalItem');
    },

    saveItemForm() {
        const idVal = document.getElementById('itemFormId').value;
        const isEdit = !!idVal;

        const categoria = document.getElementById('itemCategoria').value;
        const totalEstoque = parseInt(document.getElementById('itemEstoqueTotal').value) || 0;

        const existingItem = isEdit ? this.state.items.find(i => i.id === parseInt(idVal)) : null;
        const codigo = isEdit && existingItem ? existingItem.codigo : this.getNextItemCode(categoria);

        const itemData = {
            id: isEdit ? parseInt(idVal) : Date.now(),
            codigo: codigo,
            categoria: categoria,
            nome: document.getElementById('itemNome').value.trim(),
            estoqueTotal: totalEstoque,
            alugado: isEdit ? (existingItem?.alugado || 0) : 0,
            valorDiaria: this.parseCurrency(document.getElementById('itemValorDiaria').value),
            descricao: document.getElementById('itemDescricaoDetalhada').value.trim()
        };

        if (isEdit) {
            const idx = this.state.items.findIndex(i => i.id === itemData.id);
            if (idx !== -1) {
                this.state.items[idx] = { ...this.state.items[idx], ...itemData };
            }
            this.showToast('Item atualizado com sucesso!', 'success');
        } else {
            this.state.items.unshift(itemData);
            this.showToast('Peça adicionada ao acervo!', 'success');
        }

        this.saveState();
        this.closeModal('modalItem');
        this.renderItems();
        this.renderDashboard();
    },

    deleteItem(id) {
        const item = this.state.items.find(i => i.id === id);
        const alugado = this.getItemRentedCount(id);
        if (alugado > 0) {
            this.showToast(`Não é possível excluir: existem ${alugado} un. da peça "${item?.nome || ''}" alugadas em contratos ativos.`, 'danger');
            return;
        }

        const nome = item ? item.nome : 'este item';
        if (confirm(`Deseja realmente remover a peça "${nome}" do acervo?`)) {
            this.state.items = this.state.items.filter(i => i.id !== id);
            this.saveState();
            this.showToast('Item removido do acervo.', 'success');
            this.renderItems();
            this.renderDashboard();
        }
    },

    getItemRentedCount(itemId, excludeQuoteId = null) {
        // Soma as quantidades deste item em todos os orçamentos ativos (Aprovados ou Faturados)
        return this.state.quotes
            .filter(q => (q.status === 'Approved' || q.status === 'Invoiced') && q.id !== excludeQuoteId)
            .reduce((acc, q) => {
                const found = q.itens?.find(it => it.itemId === itemId);
                return acc + (found ? found.qtd : 0);
            }, 0);
    },

    getItemAvailable(item, excludeQuoteId = null) {
        if (!item) return 0;
        const rented = this.getItemRentedCount(item.id, excludeQuoteId);
        return Math.max(0, item.estoqueTotal - rented);
    },

    renderItems() {
        const tbody = document.getElementById('itemsTableBody');
        if (!tbody) return;

        const term = document.getElementById('inputItemSearch')?.value.toLowerCase() || '';
        const activeCat = document.querySelector('#itemCategoryFilters button.active')?.getAttribute('data-category') || 'all';

        let list = this.state.items.filter(i => {
            const matchesTerm = i.nome.toLowerCase().includes(term) || i.codigo.toLowerCase().includes(term);
            if (!matchesTerm) return false;
            if (activeCat !== 'all' && i.categoria !== activeCat) return false;
            return true;
        });

        if (list.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="8" class="text-center text-muted" style="padding: 24px;">
                        Nenhuma peça encontrada no acervo.
                    </td>
                </tr>
            `;
            return;
        }

        tbody.innerHTML = list.map(item => {
            const alugado = this.getItemRentedCount(item.id);
            const disponivel = Math.max(0, item.estoqueTotal - alugado);
            return `
                <tr>
                    <td>
                        <span class="badge-doc">${this.escape(item.codigo)}</span>
                    </td>
                    <td>
                        <div class="table-cell-title">${this.escape(item.nome)}</div>
                        <div class="table-cell-sub">${this.escape(item.descricao || '')}</div>
                    </td>
                    <td>
                        <span class="badge badge-draft">${this.escape(item.categoria)}</span>
                    </td>
                    <td><strong>${item.estoqueTotal}</strong> un.</td>
                    <td style="color: var(--neutral-600);">${alugado} un.</td>
                    <td>
                        <span class="badge ${disponivel > 0 ? 'badge-approved' : 'badge-rejected'}">
                            ${disponivel > 0 ? `${disponivel} un. livres` : '0 un. (Esgotado)'}
                        </span>
                    </td>
                    <td>
                        <strong>${this.formatBrl(item.valorDiaria)}</strong> / dia
                    </td>
                    <td style="text-align: right;">
                        <div class="table-actions">
                            <button class="btn btn-outline btn-sm" onclick="App.openItemModal(${item.id})" title="Editar">
                                Editar
                            </button>
                            <button class="btn btn-danger btn-sm" onclick="App.deleteItem(${item.id})" title="Excluir">
                                ✕
                            </button>
                        </div>
                    </td>
                </tr>
            `;
        }).join('');
    },

    // =========================================================================
    // 8. MÓDULO DE ORÇAMENTOS (QUOTES) & CALCULADOR DE LOCAÇÃO
    // =========================================================================
    setupQuotesModule() {
        const btnNew = document.getElementById('btnOpenNewQuoteModal');
        const form = document.getElementById('formQuote');
        const searchInput = document.getElementById('inputQuoteSearch');
        const itemSearchInput = document.getElementById('inputQuoteItemSearch');

        btnNew?.addEventListener('click', () => this.openQuoteModal());

        form?.addEventListener('submit', (e) => {
            e.preventDefault();
            this.saveQuoteForm();
        });

        // Recalcular quando datas mudarem
        ['quoteDataInicio', 'quoteDataFim'].forEach(id => {
            document.getElementById(id)?.addEventListener('input', () => this.calculateQuoteSummary());
        });

        // Busca de orçamentos na tabela principal
        searchInput?.addEventListener('input', () => this.renderQuotes());

        // Filtro de status de orçamentos
        document.querySelectorAll('#quoteStatusFilters button').forEach(b => {
            b.addEventListener('click', () => {
                document.querySelectorAll('#quoteStatusFilters button').forEach(x => x.classList.remove('active'));
                b.classList.add('active');
                this.renderQuotes();
            });
        });

        // FILTRO DE PEÇAS NO MODAL DE ORÇAMENTO (Tempo real por digitação e categoria)
        itemSearchInput?.addEventListener('input', () => this.renderQuoteCatalogTable());

        document.querySelectorAll('#quoteItemCategoryFilters button').forEach(b => {
            b.addEventListener('click', () => {
                document.querySelectorAll('#quoteItemCategoryFilters button').forEach(x => x.classList.remove('active'));
                b.classList.add('active');
                this.renderQuoteCatalogTable();
            });
        });

        // FILTRO DE CLIENTES NO MODAL DE ORÇAMENTO (Tempo real por digitação e tipo PF/PJ)
        const clientSearchInput = document.getElementById('inputQuoteClientSearch');
        clientSearchInput?.addEventListener('input', () => this.renderQuoteClientsTable());

        document.querySelectorAll('#quoteClientTypeFilters button').forEach(b => {
            b.addEventListener('click', () => {
                document.querySelectorAll('#quoteClientTypeFilters button').forEach(x => x.classList.remove('active'));
                b.classList.add('active');
                this.renderQuoteClientsTable();
            });
        });

        // Botão para trocar o cliente já selecionado
        document.getElementById('btnChangeQuoteClient')?.addEventListener('click', () => this.clearQuoteClient());

        // Botões de Aprovar / Recusar no rodapé do modal de orçamento
        document.getElementById('btnQuoteApprove')?.addEventListener('click', () => {
            const id = parseInt(document.getElementById('quoteFormId').value);
            if (id) {
                this.updateQuoteStatus(id, 'Approved');
                this.closeModal('modalQuote');
            }
        });

        document.getElementById('btnQuoteReject')?.addEventListener('click', () => {
            const id = parseInt(document.getElementById('quoteFormId').value);
            if (id) {
                this.updateQuoteStatus(id, 'Rejected');
                this.closeModal('modalQuote');
            }
        });
    },

    openQuoteModal(quoteId = null, preSelectedClientId = null) {
        const form = document.getElementById('formQuote');
        form.reset();
        document.getElementById('quoteFormId').value = '';
        this.state.currentQuoteItems = [];

        // Limpar campo de busca de itens e resetar filtro de categoria para "Todas"
        const itemSearch = document.getElementById('inputQuoteItemSearch');
        if (itemSearch) itemSearch.value = '';
        document.querySelectorAll('#quoteItemCategoryFilters button').forEach(x => x.classList.remove('active'));
        document.querySelector('#quoteItemCategoryFilters [data-quote-item-cat="all"]')?.classList.add('active');

        // Botões de status do rodapé (Aprovar / Recusar)
        const btnApprove = document.getElementById('btnQuoteApprove');
        const btnReject  = document.getElementById('btnQuoteReject');

        if (quoteId) {
            const q = this.state.quotes.find(x => x.id === quoteId);
            if (q) {
                document.getElementById('quoteFormId').value = q.id;
                document.getElementById('modalQuoteTitle').textContent = `Editar Orçamento #${q.numero}`;
                this.selectQuoteClient(q.clienteId);
                document.getElementById('quoteNomeEvento').value = q.evento || '';
                document.getElementById('quoteDataInicio').value = q.dataInicio;
                document.getElementById('quoteDataFim').value = q.dataFim;
                document.getElementById('quoteFrete').value = this.formatCurrency(q.frete);
                document.getElementById('quoteDesconto').value = this.formatCurrency(q.desconto);
                this.state.currentQuoteItems = [...q.itens];

                const isPending = q.status === 'Pending';
                if (btnApprove) btnApprove.style.display = isPending ? '' : 'none';
                if (btnReject)  btnReject.style.display  = isPending ? '' : 'none';
            }
        } else {
            document.getElementById('modalQuoteTitle').textContent = 'Elaboração de Orçamento de Buffet';
            document.getElementById('quoteFrete').value = '';
            document.getElementById('quoteDesconto').value = '';
            if (preSelectedClientId) {
                this.selectQuoteClient(preSelectedClientId);
            } else {
                this.clearQuoteClient();
            }
            if (btnApprove) btnApprove.style.display = 'none';
            if (btnReject)  btnReject.style.display  = 'none';

            // Datas padrão para novo orçamento (Hoje e 2 dias depois)
            document.getElementById('quoteDataInicio').value = new Date().toISOString().split('T')[0];
            document.getElementById('quoteDataFim').value = new Date(Date.now() + 2 * 86400000).toISOString().split('T')[0];
        }

        this.renderQuoteCatalogTable();
        this.renderQuoteItemsTable();
        this.calculateQuoteSummary();
        this.openModal('modalQuote');
    },

    renderQuoteClientsTable() {
        const tbody = document.getElementById('quoteClientsTableBody');
        if (!tbody) return;

        const term = document.getElementById('inputQuoteClientSearch')?.value.toLowerCase().trim() || '';
        const activeType = document.querySelector('#quoteClientTypeFilters button.active')?.getAttribute('data-quote-client-type') || 'all';

        const filtered = this.state.clients.filter(c => {
            const matchesType = (activeType === 'all') || (c.tipo === activeType);
            if (!matchesType) return false;

            if (!term) return true;
            return c.nome.toLowerCase().includes(term) ||
                   c.documento.includes(term) ||
                   (c.celular && c.celular.includes(term)) ||
                   (c.email && c.email.toLowerCase().includes(term));
        });

        if (filtered.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="4" class="text-center text-muted" style="padding: 16px;">
                        Nenhum cliente encontrado com os critérios de busca.
                    </td>
                </tr>
            `;
            return;
        }

        tbody.innerHTML = filtered.map(c => `
            <tr>
                <td>
                    <strong>${this.escape(c.nome)}</strong>
                </td>
                <td>
                    ${this.getClientTypeBadge(c.tipo)}
                    <span class="badge-doc" style="margin-left: 4px;">${this.escape(c.documento)}</span>
                </td>
                <td>
                    <span class="table-cell-sub">${this.escape(c.celular || '—')} • ${this.escape(c.cidade || '')}/${this.escape(c.estado || '')}</span>
                </td>
                <td style="text-align: right;">
                    <button type="button" class="btn btn-secondary btn-sm" onclick="App.selectQuoteClient(${c.id})">
                        + Selecionar
                    </button>
                </td>
            </tr>
        `).join('');
    },

    selectQuoteClient(clientId) {
        const client = this.state.clients.find(c => c.id === clientId);
        if (!client) return;

        document.getElementById('quoteClienteId').value = client.id;
        document.getElementById('quoteSelectedClientContent').innerHTML = `
            <div style="display: flex; align-items: center; gap: 8px;">
                <strong style="font-size: 0.95rem;">${this.escape(client.nome)}</strong>
                ${this.getClientTypeBadge(client.tipo)}
                <span class="badge-doc">${this.escape(client.documento)}</span>
            </div>
            <div class="table-cell-sub" style="margin-top: 4px;">
                ${this.escape(client.celular || 'Sem celular')} • ${this.escape(client.cidade || '')} - ${this.escape(client.estado || '')}
            </div>
        `;

        document.getElementById('quoteSelectedClientBox').style.display = 'flex';
        document.getElementById('quoteClientSearchBox').style.display = 'none';
    },

    clearQuoteClient() {
        document.getElementById('quoteClienteId').value = '';
        document.getElementById('quoteSelectedClientBox').style.display = 'none';
        document.getElementById('quoteClientSearchBox').style.display = 'block';

        const searchInput = document.getElementById('inputQuoteClientSearch');
        if (searchInput) searchInput.value = '';

        document.querySelectorAll('#quoteClientTypeFilters button').forEach(x => x.classList.remove('active'));
        document.querySelector('#quoteClientTypeFilters [data-quote-client-type="all"]')?.classList.add('active');

        this.renderQuoteClientsTable();
    },

    renderQuoteCatalogTable() {
        const tbody = document.getElementById('quoteCatalogTableBody');
        if (!tbody) return;

        const term = document.getElementById('inputQuoteItemSearch')?.value.toLowerCase().trim() || '';
        const activeCategory = document.querySelector('#quoteItemCategoryFilters button.active')?.getAttribute('data-quote-item-cat') || 'all';

        const filtered = this.state.items.filter(item => {
            const matchesCategory = (activeCategory === 'all') || (item.categoria === activeCategory);
            if (!matchesCategory) return false;

            if (!term) return true;

            return item.nome.toLowerCase().includes(term) ||
                item.codigo.toLowerCase().includes(term) ||
                item.categoria.toLowerCase().includes(term);
        });

        if (filtered.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="6" class="text-center text-muted" style="padding: 20px;">
                        Nenhuma peça do acervo encontrada com o termo "<strong>${this.escape(term)}</strong>".
                    </td>
                </tr>
            `;
            return;
        }

        const currentQuoteId = parseInt(document.getElementById('quoteFormId')?.value) || null;

        tbody.innerHTML = filtered.map(item => {
            const inQuote = this.state.currentQuoteItems.find(x => x.itemId === item.id);
            const alugado = this.getItemRentedCount(item.id, currentQuoteId);
            const disponivelGeral = Math.max(0, item.estoqueTotal - alugado);
            const qtdNoOrcamento = inQuote ? inQuote.qtd : 0;
            // Saldo restante que ainda pode ser adicionado neste orçamento:
            const restante = Math.max(0, disponivelGeral - qtdNoOrcamento);
            const isAvail = (restante > 0);

            return `
                <tr style="${inQuote ? 'background: rgba(16, 185, 129, 0.05);' : ''}">
                    <td>
                        <div style="font-weight: 600;">${this.escape(item.codigo)} - ${this.escape(item.nome)}</div>
                        ${inQuote ? `<span class="badge badge-invoiced" style="font-size: 0.72rem; margin-top: 2px;">✓ ${inQuote.qtd} un. incluídas</span>` : ''}
                    </td>
                    <td><span class="badge badge-draft">${this.escape(item.categoria)}</span></td>
                    <td style="text-align: center;">
                        <span style="font-weight: 600; color: ${isAvail ? '#10b981' : '#ef4444'};">
                            ${isAvail ? `${restante} un. livres` : '0 un. (Esgotado)'}
                        </span>
                    </td>
                    <td style="text-align: right; font-weight: 600;">
                        ${this.formatBrl(item.valorDiaria)}
                    </td>
                    <td style="text-align: center;">
                        <input type="number" id="catalogQtd_${item.id}" class="form-input" min="1" max="${restante}" value="${isAvail ? Math.min(10, restante) : 0}" 
                            ${!isAvail ? 'disabled' : ''}
                            onfocus="this.select()"
                            style="width: 70px; padding: 4px 6px; text-align: center; font-size: 0.85rem; margin: 0 auto;"
                            onkeydown="if(event.key === 'Enter'){ event.preventDefault(); App.addCatalogItemToQuote(${item.id}); }">
                    </td>
                    <td style="text-align: right;">
                        <button type="button" class="btn ${inQuote ? 'btn-outline' : 'btn-secondary'} btn-sm" 
                            onclick="App.addCatalogItemToQuote(${item.id})" title="Adicionar peça ao orçamento"
                            ${!isAvail ? 'disabled' : ''}>
                            ${inQuote ? '+ Mais' : '+ Incluir'}
                        </button>
                    </td>
                </tr>
            `;
        }).join('');
    },

    addCatalogItemToQuote(itemId) {
        const item = this.state.items.find(i => i.id === itemId);
        if (!item) return;

        const currentQuoteId = parseInt(document.getElementById('quoteFormId')?.value) || null;
        const disponivel = this.getItemAvailable(item, currentQuoteId);

        const qtdInput = document.getElementById(`catalogQtd_${itemId}`);
        const qtd = parseInt(qtdInput?.value) || 1;

        if (qtd <= 0) {
            this.showToast('Informe uma quantidade válida superior a zero.', 'danger');
            return;
        }

        const existing = this.state.currentQuoteItems.find(x => x.itemId === itemId);
        const qtdAtual = existing ? existing.qtd : 0;

        if (qtdAtual + qtd > disponivel) {
            this.showToast(`Estoque insuficiente! O acervo possui apenas ${disponivel} un. disponíveis (${qtdAtual} já incluídas).`, 'danger');
            return;
        }

        if (existing) {
            existing.qtd += qtd;
        } else {
            this.state.currentQuoteItems.push({
                itemId: item.id,
                nome: item.nome,
                valorDiaria: item.valorDiaria,
                qtd: qtd
            });
        }

        this.renderQuoteItemsTable();
        this.renderQuoteCatalogTable();
        this.calculateQuoteSummary();
        this.showToast(`Adicionado: ${item.nome} (${qtd} un.)`, 'success');
    },

    updateQuoteItemQtd(itemId, newQtd) {
        const val = parseInt(newQtd);
        if (isNaN(val) || val <= 0) {
            this.showToast('Quantidade inválida.', 'danger');
            this.renderQuoteItemsTable();
            return;
        }

        const item = this.state.items.find(i => i.id === itemId);
        const currentQuoteId = parseInt(document.getElementById('quoteFormId')?.value) || null;
        const disponivel = this.getItemAvailable(item, currentQuoteId);

        if (val > disponivel) {
            this.showToast(`Estoque insuficiente! Existem apenas ${disponivel} un. disponíveis desta peça no acervo.`, 'danger');
            this.renderQuoteItemsTable();
            return;
        }

        const quoteItem = this.state.currentQuoteItems.find(x => x.itemId === itemId);
        if (quoteItem) {
            quoteItem.qtd = val;
            this.renderQuoteItemsTable();
            this.renderQuoteCatalogTable();
            this.calculateQuoteSummary();
        }
    },

    removeQuoteItem(itemId) {
        this.state.currentQuoteItems = this.state.currentQuoteItems.filter(x => x.itemId !== itemId);
        this.renderQuoteItemsTable();
        this.renderQuoteCatalogTable();
        this.calculateQuoteSummary();
    },

    renderQuoteItemsTable() {
        const tbody = document.getElementById('quoteItemsTableBody');
        const badgeCount = document.getElementById('quoteItemsBadgeCount');
        if (badgeCount) {
            const count = this.state.currentQuoteItems.length;
            badgeCount.textContent = `${count} ${count === 1 ? 'peça incluída' : 'peças incluídas'}`;
        }
        if (!tbody) return;

        if (this.state.currentQuoteItems.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="5" class="text-center text-muted" style="padding: 16px;">
                        Nenhuma peça selecionada ainda. Utilize a busca acima para adicionar itens ao orçamento.
                    </td>
                </tr>
            `;
            return;
        }

        tbody.innerHTML = this.state.currentQuoteItems.map(item => {
            const subtotalDiaria = item.valorDiaria * item.qtd;
            return `
                <tr>
                    <td><strong>${this.escape(item.nome)}</strong></td>
                    <td>${this.formatBrl(item.valorDiaria)}</td>
                    <td style="text-align: center;">
                        <input type="number" class="form-input" min="1" value="${item.qtd}" 
                            onfocus="this.select()"
                            style="width: 75px; padding: 4px 6px; text-align: center; margin: 0 auto; font-size: 0.85rem;" 
                            onchange="App.updateQuoteItemQtd(${item.itemId}, this.value)">
                    </td>
                    <td><strong>${this.formatBrl(subtotalDiaria)}</strong> / dia</td>
                    <td style="text-align: right;">
                        <button type="button" class="btn btn-outline btn-sm" onclick="App.removeQuoteItem(${item.itemId})" title="Remover Peça">
                            ✕
                        </button>
                    </td>
                </tr>
            `;
        }).join('');
    },

    calculateQuoteSummary() {
        const start = document.getElementById('quoteDataInicio').value;
        const end = document.getElementById('quoteDataFim').value;
        const frete = this.parseCurrency(document.getElementById('quoteFrete')?.value);
        const desconto = this.parseCurrency(document.getElementById('quoteDesconto')?.value);

        let dias = 1;
        if (start && end) {
            const diffMs = new Date(end) - new Date(start);
            dias = Math.max(1, Math.ceil(diffMs / (1000 * 60 * 60 * 24)));
        }

        let subtotalLocacao = 0;
        this.state.currentQuoteItems.forEach(item => {
            subtotalLocacao += (item.valorDiaria * item.qtd) * dias;
        });

        const total = Math.max(0, subtotalLocacao + frete - desconto);

        document.getElementById('summaryDays').textContent = `${dias} ${dias === 1 ? 'diária' : 'diárias'}`;
        document.getElementById('summarySubtotal').textContent = this.formatBrl(subtotalLocacao);
        document.getElementById('summaryFrete').textContent = this.formatBrl(frete);
        document.getElementById('summaryDesconto').textContent = `- ${this.formatBrl(desconto)}`;
        document.getElementById('summaryTotal').textContent = this.formatBrl(total);

        return { dias, subtotalLocacao, frete, desconto, total };
    },

    saveQuoteForm() {
        const idVal = document.getElementById('quoteFormId').value;
        const isEdit = !!idVal;

        const clientId = parseInt(document.getElementById('quoteClienteId').value);
        if (!clientId) {
            this.showToast('Selecione o cliente contratante.', 'danger');
            return;
        }

        if (this.state.currentQuoteItems.length === 0) {
            this.showToast('Adicione ao menos um item de acervo ao orçamento.', 'danger');
            return;
        }

        const client = this.state.clients.find(c => c.id === clientId);
        const calc = this.calculateQuoteSummary();

        const quoteData = {
            id: isEdit ? parseInt(idVal) : Date.now(),
            numero: isEdit ? (this.state.quotes.find(q => q.id === parseInt(idVal))?.numero) : `ORC-2026-${String(this.state.quotes.length + 1).padStart(3, '0')}`,
            clienteId: clientId,
            clienteNome: client ? client.nome : 'Cliente',
            evento: document.getElementById('quoteNomeEvento').value.trim() || 'Locação de Itens de Buffet',
            dataInicio: document.getElementById('quoteDataInicio').value,
            dataFim: document.getElementById('quoteDataFim').value,
            dias: calc.dias,
            itens: [...this.state.currentQuoteItems],
            frete: calc.frete,
            desconto: calc.desconto,
            total: calc.total,
            status: isEdit ? (this.state.quotes.find(q => q.id === parseInt(idVal))?.status || 'Pending') : 'Pending',
            createdAt: isEdit ? undefined : new Date().toISOString().split('T')[0]
        };

        if (isEdit) {
            const idx = this.state.quotes.findIndex(q => q.id === quoteData.id);
            if (idx !== -1) {
                this.state.quotes[idx] = { ...this.state.quotes[idx], ...quoteData };
            }
            this.showToast('Orçamento atualizado com sucesso!', 'success');
        } else {
            this.state.quotes.unshift(quoteData);
            this.showToast(`Orçamento #${quoteData.numero} elaborado com sucesso!`, 'success');
        }

        this.saveState();
        this.closeModal('modalQuote');
        this.renderQuotes();
        this.renderItems();
        this.renderDashboard();
    },

    updateQuoteStatus(quoteId, newStatus) {
        const quote = this.state.quotes.find(q => q.id === quoteId);
        if (!quote) return;

        quote.status = newStatus;

        if (newStatus === 'Approved') {
            this.showToast(`Orçamento #${quote.numero} foi APROVADO!`, 'success');
        } else if (newStatus === 'Rejected') {
            this.showToast(`Orçamento #${quote.numero} marcado como RECUSADO.`, 'danger');
        }

        this.saveState();
        this.renderQuotes();
        this.renderItems();
        this.renderDashboard();
    },

    generateInvoiceFromQuote(quoteId) {
        const quote = this.state.quotes.find(q => q.id === quoteId);
        if (!quote) return;

        // Verificar se já existe fatura
        const existing = this.state.invoices.find(inv => inv.orcamentoId === quote.id);
        if (existing) {
            this.showToast(`Já existe a Fatura #${existing.numero} para este orçamento.`, 'danger');
            this.switchTab('tabFaturamento');
            return;
        }

        const newInvoice = {
            id: Date.now(),
            numero: `FAT-2026-${String(this.state.invoices.length + 90).padStart(3, '0')}`,
            orcamentoId: quote.id,
            orcamentoNumero: quote.numero,
            clienteId: quote.clienteId,
            clienteNome: quote.clienteNome,
            dataEmissao: new Date().toISOString().split('T')[0],
            dataVencimento: quote.dataInicio,
            valorTotal: quote.total,
            status: 'Open',
            condicaoPagamento: 'Pagamento antecipado até a data de retirada das peças.'
        };

        quote.status = 'Invoiced';
        this.state.invoices.unshift(newInvoice);
        this.saveState();

        this.showToast(`Fatura #${newInvoice.numero} gerada com sucesso!`, 'success');
        this.renderQuotes();
        this.renderItems();
        this.renderInvoices();
        this.renderDashboard();
        this.switchTab('tabFaturamento');
    },

    deleteQuote(id) {
        if (confirm('Deseja excluir este orçamento?')) {
            this.state.quotes = this.state.quotes.filter(q => q.id !== id);
            this.saveState();
            this.showToast('Orçamento excluído.', 'success');
            this.renderQuotes();
            this.renderItems();
            this.renderDashboard();
        }
    },

    renderQuotes() {
        const tbody = document.getElementById('quotesTableBody');
        if (!tbody) return;

        const term = document.getElementById('inputQuoteSearch')?.value.toLowerCase() || '';
        const activeStatus = document.querySelector('#quoteStatusFilters button.active')?.getAttribute('data-quote-status') || 'all';

        let list = this.state.quotes.filter(q => {
            const matchesTerm = q.numero.toLowerCase().includes(term) ||
                q.clienteNome.toLowerCase().includes(term) ||
                (q.evento && q.evento.toLowerCase().includes(term));

            if (!matchesTerm) return false;
            if (activeStatus !== 'all' && q.status !== activeStatus) return false;
            return true;
        });

        if (list.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="8" class="text-center text-muted" style="padding: 24px;">
                        Nenhum orçamento encontrado.
                    </td>
                </tr>
            `;
            return;
        }

        tbody.innerHTML = list.map(q => {
            const statusBadge = this.getQuoteStatusBadge(q.status);
            const totalItemsCount = q.itens.reduce((acc, cur) => acc + cur.qtd, 0);

            return `
                <tr>
                    <td>
                        <span class="badge-doc">${this.escape(q.numero)}</span>
                        <div class="table-cell-sub">${this.escape(q.createdAt || '')}</div>
                    </td>
                    <td>
                        <div class="table-cell-title">${this.escape(q.clienteNome)}</div>
                        <div class="table-cell-sub">${this.escape(q.evento || '')}</div>
                    </td>
                    <td>
                        <div>${this.formatDate(q.dataInicio)} até ${this.formatDate(q.dataFim)}</div>
                    </td>
                    <td>${q.dias} ${q.dias === 1 ? 'diária' : 'diárias'}</td>
                    <td>${totalItemsCount} peças</td>
                    <td><strong>${this.formatBrl(q.total)}</strong></td>
                    <td>${statusBadge}</td>
                    <td style="text-align: right;">
                        <div class="table-actions">
                            ${q.status === 'Pending' ? `
                                <button class="btn btn-secondary btn-sm" onclick="App.updateQuoteStatus(${q.id}, 'Approved')" title="Aprovar Proposta">
                                    Aprovar
                                </button>
                                <button class="btn btn-outline btn-sm" onclick="App.updateQuoteStatus(${q.id}, 'Rejected')" title="Recusar">
                                    Recusar
                                </button>
                            ` : ''}

                            ${q.status === 'Approved' ? `
                                <button class="btn btn-primary btn-sm" onclick="App.generateInvoiceFromQuote(${q.id})" title="Gerar Fatura Financeira">
                                    Faturar
                                </button>
                            ` : ''}

                            <button class="btn btn-outline btn-sm" onclick="App.viewContractModalByQuote(${q.id})" title="Ver Contrato / Ordem de Serviço">
                                Contrato
                            </button>

                            <button class="btn btn-outline btn-sm" onclick="App.openQuoteModal(${q.id})" title="Editar">
                                Editar
                            </button>

                            <button class="btn btn-danger btn-sm" onclick="App.deleteQuote(${q.id})" title="Excluir">
                                ✕
                            </button>
                        </div>
                    </td>
                </tr>
            `;
        }).join('');
    },

    // =========================================================================
    // 9. MÓDULO DE FATURAMENTO & CONTRATOS (INVOICES)
    // =========================================================================
    setupInvoicesModule() {
        const searchInput = document.getElementById('inputInvoiceSearch');

        searchInput?.addEventListener('input', () => this.renderInvoices());

        document.querySelectorAll('#invoiceStatusFilters button').forEach(b => {
            b.addEventListener('click', () => {
                document.querySelectorAll('#invoiceStatusFilters button').forEach(x => x.classList.remove('active'));
                b.classList.add('active');
                this.renderInvoices();
            });
        });
    },

    updateInvoiceStatus(invId, newStatus) {
        const inv = this.state.invoices.find(x => x.id === invId);
        if (!inv) return;

        inv.status = newStatus;
        if (newStatus === 'Paid') {
            this.showToast(`Pagamento da Fatura #${inv.numero} confirmado!`, 'success');
        } else if (newStatus === 'Cancelled') {
            this.showToast(`Fatura #${inv.numero} foi cancelada.`, 'danger');
        }

        this.saveState();
        this.renderInvoices();
        this.renderDashboard();
    },

    renderInvoices() {
        const tbody = document.getElementById('invoicesTableBody');
        if (!tbody) return;

        const term = document.getElementById('inputInvoiceSearch')?.value.toLowerCase() || '';
        const activeStatus = document.querySelector('#invoiceStatusFilters button.active')?.getAttribute('data-invoice-status') || 'all';

        let list = this.state.invoices.filter(inv => {
            const matchesTerm = inv.numero.toLowerCase().includes(term) ||
                inv.clienteNome.toLowerCase().includes(term) ||
                inv.orcamentoNumero.toLowerCase().includes(term);

            if (!matchesTerm) return false;
            if (activeStatus !== 'all' && inv.status !== activeStatus) return false;
            return true;
        });

        if (list.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="8" class="text-center text-muted" style="padding: 24px;">
                        Nenhuma fatura encontrada.
                    </td>
                </tr>
            `;
            return;
        }

        tbody.innerHTML = list.map(inv => {
            const statusBadge = this.getInvoiceStatusBadge(inv.status);

            return `
                <tr>
                    <td>
                        <span class="badge-doc">${this.escape(inv.numero)}</span>
                    </td>
                    <td>
                        <span class="table-cell-sub">${this.escape(inv.orcamentoNumero)}</span>
                    </td>
                    <td>
                        <div class="table-cell-title">${this.escape(inv.clienteNome)}</div>
                    </td>
                    <td>${this.formatDate(inv.dataEmissao)}</td>
                    <td><strong>${this.formatDate(inv.dataVencimento)}</strong></td>
                    <td><strong>${this.formatBrl(inv.valorTotal)}</strong></td>
                    <td>${statusBadge}</td>
                    <td style="text-align: right;">
                        <div class="table-actions">
                            ${inv.status === 'Open' ? `
                                <button class="btn btn-secondary btn-sm" onclick="App.updateInvoiceStatus(${inv.id}, 'Paid')" title="Dar Baixa no Pagamento">
                                    Recebido
                                </button>
                                <button class="btn btn-outline btn-sm" onclick="App.updateInvoiceStatus(${inv.id}, 'Cancelled')" title="Cancelar">
                                    Cancelar
                                </button>
                            ` : ''}

                            <button class="btn btn-primary btn-sm" onclick="App.viewContractModalByInvoice(${inv.id})" title="Ver Contrato & Recibo Oficial">
                                Imprimir Recibo
                            </button>
                        </div>
                    </td>
                </tr>
            `;
        }).join('');
    },

    // =========================================================================
    // 10. VISUALIZADOR DE CONTRATO & ORDEM DE ENTREGA/DEVOLUÇÃO
    // =========================================================================
    viewContractModalByQuote(quoteId) {
        const quote = this.state.quotes.find(q => q.id === quoteId);
        if (!quote) return;
        this.renderContractDocument(quote, null);
        this.openModal('modalContract');
    },

    viewContractModalByInvoice(invoiceId) {
        const inv = this.state.invoices.find(i => i.id === invoiceId);
        if (!inv) return;
        const quote = this.state.quotes.find(q => q.id === inv.orcamentoId) || {
            numero: inv.orcamentoNumero,
            clienteId: inv.clienteId,
            clienteNome: inv.clienteNome,
            evento: 'Locação Faturada',
            dataInicio: inv.dataVencimento,
            dataFim: inv.dataVencimento,
            dias: 1,
            itens: [],
            frete: 0,
            desconto: 0,
            total: inv.valorTotal
        };
        this.renderContractDocument(quote, inv);
        this.openModal('modalContract');
    },

    renderContractDocument(quote, invoice) {
        const area = document.getElementById('contractDocumentArea');
        if (!area) return;

        const client = this.state.clients.find(c => c.id === quote.clienteId) || {
            nome: quote.clienteNome,
            tipo: 'PF',
            documento: '—',
            celular: '—',
            email: '—',
            logradouro: '—',
            numero: '',
            cidade: 'São Paulo',
            estado: 'SP',
            cep: '—'
        };

        const docNum = invoice ? invoice.numero : quote.numero;
        const dataDoc = invoice ? invoice.dataEmissao : quote.createdAt || new Date().toISOString().split('T')[0];

        let itensHtml = '';
        if (quote.itens && quote.itens.length > 0) {
            itensHtml = quote.itens.map((it, idx) => `
                <tr>
                    <td style="width: 30px; text-align: center;">${idx + 1}</td>
                    <td><strong>${this.escape(it.nome)}</strong></td>
                    <td style="text-align: center;">${it.qtd} un.</td>
                    <td style="text-align: right;">${this.formatBrl(it.valorDiaria)}</td>
                    <td style="text-align: right;">${this.formatBrl(it.valorDiaria * it.qtd * quote.dias)}</td>
                    <td style="width: 70px; text-align: center;">[ &nbsp; ] OK</td>
                    <td style="width: 70px; text-align: center;">[ &nbsp; ] OK</td>
                </tr>
            `).join('');
        } else {
            itensHtml = `
                <tr>
                    <td colspan="7" class="text-center text-muted">Itens sob especificação contida na proposta original.</td>
                </tr>
            `;
        }

        area.innerHTML = `
            <div class="contract-header">
                <div>
                    <div class="contract-brand">EMPÓRIO DAS FESTAS LTDA</div>
                    <div style="font-size: 11px; color: #475569;">
                        Locação de Materiais e Equipamentos para Eventos e Buffet<br>
                        CNPJ: 45.678.901/0001-23 • Tel: (11) 3210-9988 • contato@emporiodasfestas.com.br<br>
                        Av. das Nações Unidas, 14261 - Morumbi, São Paulo - SP
                    </div>
                </div>
                <div class="contract-meta">
                    <strong style="font-size: 14px;">CONTRATO & ORDEM DE SERVIÇO</strong><br>
                    <strong>Nº DOCUMENTO:</strong> ${this.escape(docNum)}<br>
                    <strong>EMISSÃO:</strong> ${this.formatDate(dataDoc)}<br>
                    <strong>STATUS:</strong> ${invoice ? (invoice.status === 'Paid' ? 'PAGO / QUITADO' : 'ABERTO') : quote.status.toUpperCase()}
                </div>
            </div>

            <!-- Dados do Contratante e Evento -->
            <div class="contract-section">
                <div class="contract-section-title">1. Dados do Locatário (Cliente)</div>
                <div class="contract-grid-2">
                    <div>
                        <strong>Nome / Razão Social:</strong> ${this.escape(client.nome)}<br>
                        <strong>${client.tipo === 'PJ' ? 'CNPJ' : 'CPF'}:</strong> ${this.escape(client.documento)}<br>
                        <strong>Telefone / WhatsApp:</strong> ${this.escape(client.celular)}<br>
                        <strong>E-mail:</strong> ${this.escape(client.email)}
                    </div>
                    <div>
                        <strong>Local da Entrega / Evento:</strong><br>
                        ${this.escape(client.logradouro)}, ${this.escape(client.numero)} ${this.escape(client.complemento || '')}<br>
                        ${this.escape(client.cidade)} - ${this.escape(client.estado)} • CEP: ${this.escape(client.cep)}<br>
                        <strong>Evento / Referência:</strong> ${this.escape(quote.evento || 'Locação de Buffet')}
                    </div>
                </div>
            </div>

            <!-- Período e Logística -->
            <div class="contract-section">
                <div class="contract-section-title">2. Cronograma de Locação</div>
                <div class="contract-grid-2">
                    <div>
                        <strong>Data de Saída / Entrega:</strong> ${this.formatDate(quote.dataInicio)}<br>
                        <strong>Período Contratado:</strong> ${quote.dias} ${quote.dias === 1 ? 'diária' : 'diárias'}
                    </div>
                    <div>
                        <strong>Data de Devolução / Coleta:</strong> ${this.formatDate(quote.dataFim)}<br>
                        <strong>Responsável no Local:</strong> ${this.escape(client.nome)}
                    </div>
                </div>
            </div>

            <!-- Tabela de Peças e Conferência -->
            <div class="contract-section">
                <div class="contract-section-title">3. Relação de Itens Locados & Conferência de Devolução</div>
                <table class="contract-table">
                    <thead>
                        <tr>
                            <th>Item</th>
                            <th>Descrição da Peça</th>
                            <th style="text-align: center;">Qtd.</th>
                            <th style="text-align: right;">Diária</th>
                            <th style="text-align: right;">Total</th>
                            <th style="text-align: center;">Saída</th>
                            <th style="text-align: center;">Retorno</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${itensHtml}
                    </tbody>
                </table>
            </div>

            <!-- Valores e Condições -->
            <div class="contract-section">
                <div class="contract-section-title">4. Resumo Financeiro</div>
                <div style="display: flex; justify-content: flex-end;">
                    <div style="width: 320px; font-size: 12px;">
                        <div style="display: flex; justify-content: space-between; margin-bottom: 4px;">
                            <span>Subtotal Peças:</span>
                            <span>${this.formatBrl(quote.total - (quote.frete || 0) + (quote.desconto || 0))}</span>
                        </div>
                        <div style="display: flex; justify-content: space-between; margin-bottom: 4px;">
                            <span>Taxa de Transporte / Frete:</span>
                            <span>${this.formatBrl(quote.frete || 0)}</span>
                        </div>
                        <div style="display: flex; justify-content: space-between; margin-bottom: 4px;">
                            <span>Desconto Concedido:</span>
                            <span>- ${this.formatBrl(quote.desconto || 0)}</span>
                        </div>
                        <div style="display: flex; justify-content: space-between; font-weight: bold; font-size: 14px; border-top: 1px solid #000; padding-top: 6px; margin-top: 6px;">
                            <span>VALOR TOTAL:</span>
                            <span>${this.formatBrl(quote.total)}</span>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Cláusula Padrão de Reposição e Conservação -->
            <div class="contract-terms">
                <strong>TERMO DE RESPONSABILIDADE & CONFERÊNCIA:</strong><br>
                1. O Locatário declara ter recebido os materiais acima discriminados limpos, embalados e em perfeito estado de conservação.<br>
                2. Na hipótese de extravio, quebra, lascas ou avarias irreparáveis, o locatário se compromete a indenizar o valor de reposição da peça conforme tabela vigente da Locadora.<br>
                3. A devolução deverá ocorrer na data aprazada. O atraso sem anuência prévia acarretará a cobrança de diárias adicionais pro rata die.
            </div>

            <!-- Linhas de Assinatura com espaço amplo para assinatura física -->
            <div class="contract-signatures">
                <div class="sig-box">
                    <div class="sig-space"></div>
                    <div class="sig-line">EMPÓRIO DAS FESTAS LTDA (Locador)</div>
                    <div style="font-size: 11px; color: #64748b; margin-top: 2px;">Administração e Expedição</div>
                </div>
                <div class="sig-box">
                    <div class="sig-space"></div>
                    <div class="sig-line">${this.escape(client.nome)} (Locatário)</div>
                    <div style="font-size: 11px; color: #64748b; margin-top: 2px;">Documento: ${this.escape(client.documento)}</div>
                </div>
            </div>
        `;
    },

    // =========================================================================
    // 11. DASHBOARD EM TEMPO REAL
    // =========================================================================
    renderDashboard() {
        // 1. KPIs
        const activeQuotes = this.state.quotes.filter(q => q.status === 'Pending' || q.status === 'Approved');
        const activeQuotesTotal = activeQuotes.reduce((acc, q) => acc + q.total, 0);

        document.getElementById('kpiActiveQuotes').textContent = activeQuotes.length;
        document.getElementById('kpiQuotesValue').textContent = this.formatBrl(activeQuotesTotal);

        const clientsPf = this.state.clients.filter(c => c.tipo === 'PF').length;
        const clientsPj = this.state.clients.filter(c => c.tipo === 'PJ').length;
        document.getElementById('kpiTotalClients').textContent = this.state.clients.length;
        document.getElementById('kpiClientsPfPj').textContent = `${clientsPf} PF • ${clientsPj} PJ`;

        const totalItemsStock = this.state.items.reduce((acc, i) => acc + i.estoqueTotal, 0);
        const totalItemsRented = this.state.items.reduce((acc, i) => acc + this.getItemRentedCount(i.id), 0);
        const availRate = totalItemsStock > 0 ? Math.round(((totalItemsStock - totalItemsRented) / totalItemsStock) * 100) : 100;

        document.getElementById('kpiTotalItems').textContent = totalItemsStock;
        document.getElementById('kpiAvailableRate').textContent = `${availRate}%`;

        const totalInvoiced = this.state.invoices.reduce((acc, i) => acc + i.valorTotal, 0);
        document.getElementById('kpiTotalInvoiced').textContent = this.formatBrl(totalInvoiced);
        document.getElementById('kpiInvoicesCount').textContent = this.state.invoices.length;

        // 2. Agenda de Locações e Devoluções
        const tableBody = document.getElementById('dashboardScheduleTableBody');
        if (tableBody) {
            const upcoming = [...this.state.quotes].sort((a, b) => new Date(a.dataInicio) - new Date(b.dataInicio)).slice(0, 5);

            if (upcoming.length === 0) {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="6" class="text-center text-muted" style="padding: 20px;">
                            Nenhum evento agendado no momento.
                        </td>
                    </tr>
                `;
            } else {
                tableBody.innerHTML = upcoming.map(q => {
                    const stBadge = this.getQuoteStatusBadge(q.status);

                    return `
                        <tr>
                            <td>
                                <span class="badge-doc">${this.escape(q.numero)}</span>
                                <div class="table-cell-sub">${this.escape(q.evento || '')}</div>
                            </td>
                            <td><strong>${this.escape(q.clienteNome)}</strong></td>
                            <td>${this.formatDate(q.dataInicio)} - ${this.formatDate(q.dataFim)}</td>
                            <td>${this.formatBrl(q.total)}</td>
                            <td>${stBadge}</td>
                            <td style="text-align: right;">
                                <button class="btn btn-outline btn-sm" onclick="App.viewContractModalByQuote(${q.id})">
                                    Contrato
                                </button>
                            </td>
                        </tr>
                    `;
                }).join('');
            }
        }

        // 3. Categorias do Acervo
        const catList = document.getElementById('dashboardCategoriesList');
        if (catList) {
            const categories = [
                'Louças & Pratos',
                'Taças & Copos',
                'Talheres',
                'Réchauds & Prataria',
                'Toalhas & Tecidos',
                'Mobiliário'
            ];

            catList.innerHTML = categories.map(cat => {
                const itemsInCat = this.state.items.filter(i => i.categoria === cat);
                const totalInCat = itemsInCat.reduce((acc, i) => acc + i.estoqueTotal, 0);
                const rentedInCat = itemsInCat.reduce((acc, i) => acc + this.getItemRentedCount(i.id), 0);
                const pct = totalInCat > 0 ? Math.round((rentedInCat / totalInCat) * 100) : 0;

                return `
                    <div>
                        <div style="display: flex; justify-content: space-between; font-size: 0.8125rem; margin-bottom: 4px;">
                            <span class="font-semibold">${cat}</span>
                            <span class="text-secondary">${rentedInCat} de ${totalInCat} locados (${pct}%)</span>
                        </div>
                        <div style="height: 6px; background: var(--neutral-100); border-radius: 9999px; overflow: hidden; border: 1px solid var(--border-color);">
                            <div style="width: ${pct}%; height: 100%; background: var(--neutral-900);"></div>
                        </div>
                    </div>
                `;
            }).join('');
        }
    },

    renderAll() {
        this.renderDashboard();
        this.renderClients();
        this.renderItems();
        this.renderQuotes();
        this.renderInvoices();
    },

    // =========================================================================
    // 12. UTILITÁRIOS (FORMATAÇÃO, ESCAPE, TOASTS)
    // =========================================================================
    getQuoteStatusBadge(status) {
        const badges = {
            Pending: '<span class="badge badge-pending">Pendente</span>',
            Approved: '<span class="badge badge-approved">✓ Aprovado</span>',
            Invoiced: '<span class="badge badge-invoiced">💳 Faturado</span>',
            Rejected: '<span class="badge badge-rejected">Recusado</span>'
        };
        return badges[status] || `<span class="badge">${this.escape(status)}</span>`;
    },

    getInvoiceStatusBadge(status) {
        const badges = {
            Open: '<span class="badge badge-draft">Aberta</span>',
            Paid: '<span class="badge badge-paid">✓ Paga</span>',
            Cancelled: '<span class="badge badge-cancelled">Cancelada</span>'
        };
        return badges[status] || `<span class="badge">${this.escape(status)}</span>`;
    },

    getClientTypeBadge(tipo) {
        return `<span class="badge ${tipo === 'PF' ? 'badge-draft' : 'badge-invoiced'}">${tipo}</span>`;
    },

    formatCurrency(val) {
        if (!val || val === 0) return '';
        return Number(val).toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    },

    parseCurrency(val) {
        if (!val) return 0;
        if (typeof val === 'number') return val;
        const clean = String(val).replace(/\D/g, '');
        return clean ? (parseInt(clean, 10) / 100) : 0;
    },

    maskCurrency(input, onUpdate) {
        if (!input) return;

        input.addEventListener('input', () => {
            const raw = input.value.replace(/\D/g, '');
            if (!raw) {
                input.value = '';
            } else {
                const cents = parseInt(raw, 10);
                input.value = (cents / 100).toLocaleString('pt-BR', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2
                });
            }
            if (onUpdate) onUpdate();
        });

        input.addEventListener('focus', () => {
            if (input.value === '0,00' || input.value === '0') {
                input.value = '';
            } else {
                input.select();
            }
        });
    },

    formatBrl(val) {
        return (val || 0).toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
    },

    formatDate(str) {
        if (!str) return '—';
        const parts = str.split('-');
        if (parts.length === 3) {
            return `${parts[2]}/${parts[1]}/${parts[0]}`;
        }
        return str;
    },

    escape(text) {
        if (!text) return '';
        const map = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#039;'
        };
        return String(text).replace(/[&<>"']/g, m => map[m]);
    },

    showToast(msg, type = 'success') {
        const c = document.getElementById('toastContainer');
        if (!c) return;

        const el = document.createElement('div');
        el.className = `toast ${type === 'danger' ? 'toast-danger' : ''}`;
        el.innerHTML = `
            <span style="font-weight: 700;">${type === 'success' ? '✓' : '✕'}</span>
            <span>${this.escape(msg)}</span>
        `;
        c.appendChild(el);

        setTimeout(() => {
            el.style.opacity = '0';
            el.style.transform = 'translateY(-6px)';
            el.style.transition = 'all 0.2s ease';
            setTimeout(() => el.remove(), 250);
        }, 3500);
    }
};

window.App = App;
