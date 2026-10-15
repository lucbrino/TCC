/**
 * Buffet Rental — Sistema de Gestão e Locação de Itens para Buffet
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
        const storedClients = localStorage.getItem('buffet_clients');
        const storedItems = localStorage.getItem('buffet_items');
        const storedQuotes = localStorage.getItem('buffet_quotes');
        const storedInvoices = localStorage.getItem('buffet_invoices');

        if (storedClients && storedItems && storedQuotes && storedInvoices) {
            this.state.clients = JSON.parse(storedClients);
            this.state.items = JSON.parse(storedItems);
            this.state.quotes = JSON.parse(storedQuotes);
            this.state.invoices = JSON.parse(storedInvoices);
        } else {
            this.resetDemoData(false);
        }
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
                v = v.replace(/^(\d{5})(\d)/, '$1-$2');
                e.target.value = v;
                if (v.replace(/\D/g, '').length === 8) {
                    this.lookupCep(v.replace(/\D/g, ''));
                }
            });
        }
    },

    async lookupCep(cepNumbers) {
        try {
            const res = await fetch(`https://viacep.com.br/ws/${cepNumbers}/json/`);
            const data = await res.json();
            if (data && !data.erro) {
                document.getElementById('clientLogradouro').value = data.logradouro || '';
                document.getElementById('clientCidade').value = data.localidade || '';
                document.getElementById('clientEstado').value = data.uf || '';
                document.getElementById('clientNumero').focus();
                this.showToast('Endereço preenchido automaticamente via CEP!', 'success');
            }
        } catch (e) {
            console.warn('ViaCEP offline ou inacessível:', e);
        }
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
            window.print();
        });
    },

    openModal(modalId) {
        const modal = document.getElementById(modalId);
        if (modal) {
            modal.classList.add('open');
            modal.setAttribute('aria-hidden', 'false');
        }
    },

    closeModal(modalId) {
        const modal = document.getElementById(modalId);
        if (modal) {
            modal.classList.remove('open');
            modal.setAttribute('aria-hidden', 'true');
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

        if (clientId) {
            const client = this.state.clients.find(c => c.id === clientId);
            if (client) {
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
        if (confirm('Deseja realmente remover este cliente? Os orçamentos vinculados permanecerão arquivados.')) {
            this.state.clients = this.state.clients.filter(c => c.id !== id);
            this.saveState();
            this.showToast('Cliente removido.', 'success');
            this.renderClients();
            this.renderDashboard();
        }
    },

    renderClients() {
        const tbody = document.getElementById('clientsTableBody');
        if (!tbody) return;

        const term = document.getElementById('inputClientSearch')?.value.toLowerCase() || '';
        const activeFilter = document.querySelector('[data-client-filter].active')?.getAttribute('data-client-filter') || 'all';

        let list = this.state.clients.filter(c => {
            const matchesTerm = c.nome.toLowerCase().includes(term) ||
                c.documento.includes(term) ||
                c.email.toLowerCase().includes(term);

            if (!matchesTerm) return false;
            if (activeFilter === 'pf') return c.tipo === 'PF';
            if (activeFilter === 'pj') return c.tipo === 'PJ';
            return true;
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
                        <span class="badge ${c.tipo === 'PF' ? 'badge-draft' : 'badge-invoiced'}">${c.tipo}</span>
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
    },

    openItemModal(itemId = null) {
        const form = document.getElementById('formItem');
        form.reset();
        document.getElementById('itemFormId').value = '';
        document.getElementById('modalItemTitle').textContent = 'Novo Item de Acervo';

        if (itemId) {
            const item = this.state.items.find(i => i.id === itemId);
            if (item) {
                document.getElementById('itemFormId').value = item.id;
                document.getElementById('modalItemTitle').textContent = 'Editar Item de Acervo';
                document.getElementById('itemCodigo').value = item.codigo;
                document.getElementById('itemCategoria').value = item.categoria;
                document.getElementById('itemNome').value = item.nome;
                document.getElementById('itemEstoqueTotal').value = item.estoqueTotal;
                document.getElementById('itemValorDiaria').value = item.valorDiaria.toFixed(2);
                document.getElementById('itemDescricaoDetalhada').value = item.descricao || '';
            }
        }

        this.openModal('modalItem');
    },

    saveItemForm() {
        const idVal = document.getElementById('itemFormId').value;
        const isEdit = !!idVal;

        const totalEstoque = parseInt(document.getElementById('itemEstoqueTotal').value) || 0;
        const itemData = {
            id: isEdit ? parseInt(idVal) : Date.now(),
            codigo: document.getElementById('itemCodigo').value.trim().toUpperCase(),
            categoria: document.getElementById('itemCategoria').value,
            nome: document.getElementById('itemNome').value.trim(),
            estoqueTotal: totalEstoque,
            alugado: isEdit ? (this.state.items.find(i => i.id === parseInt(idVal))?.alugado || 0) : 0,
            valorDiaria: parseFloat(document.getElementById('itemValorDiaria').value) || 0,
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
        if (confirm('Deseja remover este item do acervo?')) {
            this.state.items = this.state.items.filter(i => i.id !== id);
            this.saveState();
            this.showToast('Item removido do acervo.', 'success');
            this.renderItems();
            this.renderDashboard();
        }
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
            const disponivel = Math.max(0, item.estoqueTotal - item.alugado);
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
                    <td style="color: var(--neutral-600);">${item.alugado} un.</td>
                    <td>
                        <span class="badge ${disponivel > 0 ? 'badge-approved' : 'badge-rejected'}">
                            ${disponivel} un. livres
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
        const btnAddItem = document.getElementById('btnAddItemToQuote');
        const searchInput = document.getElementById('inputQuoteSearch');

        btnNew?.addEventListener('click', () => this.openQuoteModal());

        btnAddItem?.addEventListener('click', () => this.addItemToCurrentQuote());

        form?.addEventListener('submit', (e) => {
            e.preventDefault();
            this.saveQuoteForm();
        });

        // Recalcular quando datas ou frete mudarem
        ['quoteDataInicio', 'quoteDataFim', 'quoteFrete', 'quoteDesconto'].forEach(id => {
            document.getElementById(id)?.addEventListener('input', () => this.calculateQuoteSummary());
        });

        searchInput?.addEventListener('input', () => this.renderQuotes());

        document.querySelectorAll('#quoteStatusFilters button').forEach(b => {
            b.addEventListener('click', () => {
                document.querySelectorAll('#quoteStatusFilters button').forEach(x => x.classList.remove('active'));
                b.classList.add('active');
                this.renderQuotes();
            });
        });
    },

    openQuoteModal(quoteId = null, preSelectedClientId = null) {
        const form = document.getElementById('formQuote');
        form.reset();
        document.getElementById('quoteFormId').value = '';
        this.state.currentQuoteItems = [];

        // Preencher dropdown de clientes
        const clientSelect = document.getElementById('quoteClienteSelect');
        clientSelect.innerHTML = '<option value="">Selecione o cliente...</option>' +
            this.state.clients.map(c => `<option value="${c.id}">${this.escape(c.nome)} (${c.tipo}: ${c.documento})</option>`).join('');

        // Preencher dropdown de itens de acervo
        const itemSelect = document.getElementById('quoteAddItemSelect');
        itemSelect.innerHTML = '<option value="">Escolha um item...</option>' +
            this.state.items.map(i => `<option value="${i.id}">${this.escape(i.codigo)} - ${this.escape(i.nome)} (${this.formatBrl(i.valorDiaria)}/dia)</option>`).join('');

        // Datas padrão (Hoje e 2 dias depois)
        const today = new Date().toISOString().split('T')[0];
        const nextTwoDays = new Date(Date.now() + 2 * 86400000).toISOString().split('T')[0];
        document.getElementById('quoteDataInicio').value = today;
        document.getElementById('quoteDataFim').value = nextTwoDays;

        if (preSelectedClientId) {
            clientSelect.value = preSelectedClientId;
        }

        if (quoteId) {
            const q = this.state.quotes.find(x => x.id === quoteId);
            if (q) {
                document.getElementById('quoteFormId').value = q.id;
                document.getElementById('modalQuoteTitle').textContent = `Editar Orçamento #${q.numero}`;
                clientSelect.value = q.clienteId;
                document.getElementById('quoteNomeEvento').value = q.evento || '';
                document.getElementById('quoteDataInicio').value = q.dataInicio;
                document.getElementById('quoteDataFim').value = q.dataFim;
                document.getElementById('quoteFrete').value = (q.frete || 0).toFixed(2);
                document.getElementById('quoteDesconto').value = (q.desconto || 0).toFixed(2);
                this.state.currentQuoteItems = [...q.itens];
            }
        } else {
            document.getElementById('modalQuoteTitle').textContent = 'Elaboração de Orçamento de Buffet';
        }

        this.renderQuoteItemsTable();
        this.calculateQuoteSummary();
        this.openModal('modalQuote');
    },

    addItemToCurrentQuote() {
        const itemSelect = document.getElementById('quoteAddItemSelect');
        const qtdInput = document.getElementById('quoteAddItemQtd');

        const itemId = parseInt(itemSelect.value);
        const qtd = parseInt(qtdInput.value) || 0;

        if (!itemId || qtd <= 0) {
            this.showToast('Selecione um item e informe uma quantidade válida.', 'danger');
            return;
        }

        const item = this.state.items.find(i => i.id === itemId);
        if (!item) return;

        // Se já existe na lista, apenas incrementa
        const existing = this.state.currentQuoteItems.find(x => x.itemId === itemId);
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

        itemSelect.value = '';
        qtdInput.value = '10';
        this.renderQuoteItemsTable();
        this.calculateQuoteSummary();
        this.showToast(`Adicionado: ${item.nome} (${qtd} un.)`, 'success');
    },

    removeQuoteItem(itemId) {
        this.state.currentQuoteItems = this.state.currentQuoteItems.filter(x => x.itemId !== itemId);
        this.renderQuoteItemsTable();
        this.calculateQuoteSummary();
    },

    renderQuoteItemsTable() {
        const tbody = document.getElementById('quoteItemsTableBody');
        if (!tbody) return;

        if (this.state.currentQuoteItems.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="5" class="text-center text-muted" style="padding: 16px;">
                        Nenhuma peça selecionada ainda. Adicione itens acima.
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
                    <td><strong>${item.qtd}</strong> un.</td>
                    <td>${this.formatBrl(subtotalDiaria)} / dia</td>
                    <td style="text-align: right;">
                        <button type="button" class="btn btn-outline btn-sm" onclick="App.removeQuoteItem(${item.itemId})" title="Remover">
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
        const frete = parseFloat(document.getElementById('quoteFrete').value) || 0;
        const desconto = parseFloat(document.getElementById('quoteDesconto').value) || 0;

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

        const clientId = parseInt(document.getElementById('quoteClienteSelect').value);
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
            let statusBadge = '';
            if (q.status === 'Pending') statusBadge = '<span class="badge badge-pending">Pendente</span>';
            else if (q.status === 'Approved') statusBadge = '<span class="badge badge-approved">✓ Aprovado</span>';
            else if (q.status === 'Invoiced') statusBadge = '<span class="badge badge-invoiced">💳 Faturado</span>';
            else if (q.status === 'Rejected') statusBadge = '<span class="badge badge-rejected">Recusado</span>';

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
            let statusBadge = '';
            if (inv.status === 'Open') statusBadge = '<span class="badge badge-draft">Aberta</span>';
            else if (inv.status === 'Paid') statusBadge = '<span class="badge badge-paid">✓ Paga</span>';
            else if (inv.status === 'Cancelled') statusBadge = '<span class="badge badge-cancelled">Cancelada</span>';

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
                    <div class="contract-brand">BUFFET RENTAL LTDA</div>
                    <div style="font-size: 11px; color: #475569;">
                        Locação de Materiais e Equipamentos para Eventos e Buffet<br>
                        CNPJ: 45.678.901/0001-23 • Tel: (11) 3210-9988 • contato@buffetrental.com.br<br>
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

            <!-- Linhas de Assinatura -->
            <div class="contract-signatures">
                <div>
                    <div class="sig-line">BUFFET RENTAL LTDA (Locador)</div>
                    <div style="font-size: 11px; color: #64748b;">Administração e Expedição</div>
                </div>
                <div>
                    <div class="sig-line">${this.escape(client.nome)} (Locatário)</div>
                    <div style="font-size: 11px; color: #64748b;">Documento: ${this.escape(client.documento)}</div>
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
        const totalItemsRented = this.state.items.reduce((acc, i) => acc + i.alugado, 0);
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
                    let stBadge = '';
                    if (q.status === 'Pending') stBadge = '<span class="badge badge-pending">Pendente</span>';
                    else if (q.status === 'Approved') stBadge = '<span class="badge badge-approved">✓ Aprovado</span>';
                    else if (q.status === 'Invoiced') stBadge = '<span class="badge badge-invoiced">💳 Faturado</span>';
                    else stBadge = '<span class="badge badge-rejected">Recusado</span>';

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
                const rentedInCat = itemsInCat.reduce((acc, i) => acc + i.alugado, 0);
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
