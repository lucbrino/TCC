// Web Application UI Logic & Customer API Integration

document.addEventListener('DOMContentLoaded', () => {
    initializeApplication();
});

function initializeApplication() {
    setupAuthenticationListeners();
    setupLoginForm();
    setupInputMasks();
    setupZipCodeLookup();
    setupDocumentTypeToggle();
    setupCustomerForm();
    setupSearchInput();
    renderViewState();
}

// ==========================================
// TOAST NOTIFICATIONS
// ==========================================
function showToast(message, toastType = 'success') {
    const toastContainer = document.getElementById('toastContainer');
    if (!toastContainer) return;

    const toastElement = document.createElement('div');
    toastElement.className = `toast ${toastType}`;
    
    const statusIcon = toastType === 'success' ? '✓' : '✕';
    toastElement.innerHTML = `
        <span style="font-weight: bold; color: ${toastType === 'success' ? 'var(--success)' : 'var(--danger)'}">${statusIcon}</span>
        <span>${message}</span>
    `;

    toastContainer.appendChild(toastElement);

    setTimeout(() => {
        toastElement.style.opacity = '0';
        toastElement.style.transform = 'translateX(30px)';
        toastElement.style.transition = 'all 0.3s ease';
        setTimeout(() => toastElement.remove(), 300);
    }, 4000);
}

// ==========================================
// VIEW STATE MANAGEMENT (AUTH vs DASHBOARD)
// ==========================================
function renderViewState() {
    const authWrapper = document.getElementById('authWrapper');
    const dashboardWrapper = document.getElementById('dashboardWrapper');
    const userDisplay = document.getElementById('navUserDisplay');

    if (Auth.isAuthenticated()) {
        authWrapper.style.display = 'none';
        dashboardWrapper.style.display = 'flex';
        const authenticatedUser = Auth.getUser();
        if (authenticatedUser && userDisplay) {
            userDisplay.textContent = authenticatedUser.username || 'Administrador';
        }
        loadCustomers();
    } else {
        authWrapper.style.display = 'flex';
        dashboardWrapper.style.display = 'none';
    }
}

function setupAuthenticationListeners() {
    window.addEventListener('auth:changed', () => renderViewState());
    window.addEventListener('auth:unauthorized', () => {
        showToast('Sessão expirada. Faça login novamente.', 'danger');
        renderViewState();
    });

    const logoutButton = document.getElementById('btnLogout');
    if (logoutButton) {
        logoutButton.addEventListener('click', () => {
            Auth.logout();
            showToast('Você saiu da plataforma.', 'success');
        });
    }
}

// ==========================================
// LOGIN FORM
// ==========================================
function setupLoginForm() {
    const loginForm = document.getElementById('loginForm');
    const submitButton = document.getElementById('btnLoginSubmit');
    const submitButtonText = document.getElementById('loginBtnText');
    const submitSpinner = document.getElementById('loginBtnSpinner');

    if (!loginForm) return;

    loginForm.addEventListener('submit', async (submitEvent) => {
        submitEvent.preventDefault();
        const emailAddress = document.getElementById('loginEmail').value.trim();
        const password = document.getElementById('loginPassword').value;

        if (!emailAddress || !password) {
            showToast('Preencha seu e-mail e senha.', 'danger');
            return;
        }

        submitButton.disabled = true;
        submitButtonText.textContent = 'Autenticando...';
        submitSpinner.style.display = 'inline-block';

        try {
            await Auth.login(emailAddress, password);
            showToast('Login realizado com sucesso!', 'success');
            renderViewState();
        } catch (error) {
            showToast(error.message || 'Erro ao realizar login.', 'danger');
        } finally {
            submitButton.disabled = false;
            submitButtonText.textContent = 'Entrar na Plataforma';
            submitSpinner.style.display = 'none';
        }
    });
}

// ==========================================
// DOCUMENT TYPE TOGGLE (CPF vs CNPJ)
// ==========================================
let currentDocumentType = 'cpf';

function setupDocumentTypeToggle() {
    const individualToggleButton = document.getElementById('btnTogglePf');
    const companyToggleButton = document.getElementById('btnTogglePj');
    const documentLabel = document.getElementById('labelDocumento');
    const documentInput = document.getElementById('inputDocumento');

    if (!individualToggleButton || !companyToggleButton || !documentInput) return;

    individualToggleButton.addEventListener('click', () => {
        currentDocumentType = 'cpf';
        individualToggleButton.classList.add('active');
        companyToggleButton.classList.remove('active');
        documentLabel.innerHTML = 'CPF <span class="required">*</span>';
        documentInput.placeholder = '000.000.000-00';
        documentInput.value = '';
    });

    companyToggleButton.addEventListener('click', () => {
        currentDocumentType = 'cnpj';
        companyToggleButton.classList.add('active');
        individualToggleButton.classList.remove('active');
        documentLabel.innerHTML = 'CNPJ <span class="required">*</span>';
        documentInput.placeholder = '00.000.000/0000-00';
        documentInput.value = '';
    });
}

// ==========================================
// INPUT MASKS
// ==========================================
function setupInputMasks() {
    const documentInput = document.getElementById('inputDocumento');
    const phoneInput = document.getElementById('inputCelular');
    const zipCodeInput = document.getElementById('inputCep');

    if (documentInput) {
        documentInput.addEventListener('input', (inputEvent) => {
            const rawDigits = inputEvent.target.value.replace(/\D/g, '');
            let formattedDocument = rawDigits;

            if (currentDocumentType === 'cpf') {
                formattedDocument = rawDigits.slice(0, 11);
                formattedDocument = formattedDocument.replace(/(\d{3})(\d)/, '$1.$2');
                formattedDocument = formattedDocument.replace(/(\d{3})(\d)/, '$1.$2');
                formattedDocument = formattedDocument.replace(/(\d{3})(\d{1,2})$/, '$1-$2');
            } else {
                formattedDocument = rawDigits.slice(0, 14);
                formattedDocument = formattedDocument.replace(/^(\d{2})(\d)/, '$1.$2');
                formattedDocument = formattedDocument.replace(/^(\d{2})\.(\d{3})(\d)/, '$1.$2.$3');
                formattedDocument = formattedDocument.replace(/\.(\d{3})(\d)/, '.$1/$2');
                formattedDocument = formattedDocument.replace(/(\d{4})(\d{1,2})$/, '$1-$2');
            }

            inputEvent.target.value = formattedDocument;
        });
    }

    if (phoneInput) {
        phoneInput.addEventListener('input', (inputEvent) => {
            const rawDigits = inputEvent.target.value.replace(/\D/g, '').slice(0, 11);
            let formattedPhone = rawDigits;

            if (rawDigits.length > 10) {
                formattedPhone = rawDigits.replace(/^(\d{2})(\d{5})(\d{4})$/, '($1) $2-$3');
            } else if (rawDigits.length > 5) {
                formattedPhone = rawDigits.replace(/^(\d{2})(\d{4})(\d{0,4})$/, '($1) $2-$3');
            } else if (rawDigits.length > 2) {
                formattedPhone = rawDigits.replace(/^(\d{2})(\d{0,5})$/, '($1) $2');
            }

            inputEvent.target.value = formattedPhone;
        });
    }

    if (zipCodeInput) {
        zipCodeInput.addEventListener('input', (inputEvent) => {
            const rawDigits = inputEvent.target.value.replace(/\D/g, '').slice(0, 8);
            let formattedZipCode = rawDigits;

            if (rawDigits.length > 5) {
                formattedZipCode = rawDigits.replace(/^(\d{5})(\d{1,3})$/, '$1-$2');
            }

            inputEvent.target.value = formattedZipCode;
        });
    }
}

// ==========================================
// AUTOMATIC ADDRESS LOOKUP (ViaCEP)
// ==========================================
let lastSearchedZipCode = '';

function setupZipCodeLookup() {
    const zipCodeInput = document.getElementById('inputCep');
    const zipCodeLabel = document.querySelector('label[for="inputCep"]');
    if (!zipCodeInput) return;

    const performLookup = async () => {
        const cleanZipCode = zipCodeInput.value.replace(/\D/g, '');
        if (cleanZipCode.length !== 8) return;
        if (cleanZipCode === lastSearchedZipCode) return;

        lastSearchedZipCode = cleanZipCode;

        const streetInput = document.getElementById('inputLogradouro');
        const cityInput = document.getElementById('inputCidade');
        const stateInput = document.getElementById('inputEstado');
        const numberInput = document.getElementById('inputNumero');

        const originalLabelHtml = zipCodeLabel ? zipCodeLabel.innerHTML : '';
        if (zipCodeLabel) {
            zipCodeLabel.innerHTML = 'CEP <span style="font-size: 0.75rem; color: var(--primary);"><span class="spinner" style="width:12px;height:12px;vertical-align:middle;margin-right:4px;"></span>Buscando endereço...</span>';
        }

        try {
            const apiResponse = await fetch(`https://viacep.com.br/ws/${cleanZipCode}/json/`);
            if (!apiResponse.ok) {
                throw new Error('Falha ao comunicar com o serviço de CEP.');
            }

            const addressData = await apiResponse.json();

            if (addressData.erro) {
                showToast('CEP não localizado no ViaCEP. Por favor, preencha manualmente.', 'danger');
                return;
            }

            if (streetInput && addressData.logradouro) streetInput.value = addressData.logradouro;
            if (cityInput && addressData.localidade) cityInput.value = addressData.localidade;
            if (stateInput && addressData.uf) stateInput.value = addressData.uf.toUpperCase();

            showToast(`Endereço localizado: ${addressData.localidade}/${addressData.uf}`, 'success');

            if (numberInput) {
                numberInput.focus();
            }
        } catch (error) {
            console.error('Error querying ViaCEP:', error);
            showToast('Erro ao consultar CEP automaticamente. Preencha manualmente.', 'danger');
        } finally {
            if (zipCodeLabel) {
                zipCodeLabel.innerHTML = originalLabelHtml || 'CEP';
            }
        }
    };

    zipCodeInput.addEventListener('input', () => {
        const cleanZipCode = zipCodeInput.value.replace(/\D/g, '');
        if (cleanZipCode.length === 8) {
            performLookup();
        } else {
            lastSearchedZipCode = '';
        }
    });

    zipCodeInput.addEventListener('blur', () => {
        performLookup();
    });
}

// ==========================================
// CUSTOMER REGISTRATION FORM
// ==========================================
function setupCustomerForm() {
    const customerForm = document.getElementById('clienteForm');
    const submitButton = document.getElementById('btnSubmitCliente');

    if (!customerForm) return;

    customerForm.addEventListener('submit', async (submitEvent) => {
        submitEvent.preventDefault();

        const fullName = document.getElementById('inputNome').value.trim();
        const emailAddress = document.getElementById('inputEmail').value.trim();
        const numericPhone = document.getElementById('inputCelular').value.replace(/\D/g, '');
        const numericDocument = document.getElementById('inputDocumento').value.replace(/\D/g, '');
        const birthDate = document.getElementById('inputDataNascimento').value;
        const notes = document.getElementById('inputObservacao').value.trim();

        // Mandatory address fields
        const numericZipCode = document.getElementById('inputCep').value.replace(/\D/g, '');
        const streetAddress = document.getElementById('inputLogradouro').value.trim();
        const addressNumber = document.getElementById('inputNumero').value.trim();
        const complement = document.getElementById('inputComplemento').value.trim();
        const city = document.getElementById('inputCidade').value.trim();
        const stateAbbreviation = document.getElementById('inputEstado').value.trim().toUpperCase();

        if (!fullName || !emailAddress || !numericPhone || !numericDocument || !birthDate || !numericZipCode || !streetAddress || !addressNumber || !city || !stateAbbreviation) {
            showToast('Por favor, preencha todos os campos obrigatórios (*), incluindo o endereço completo.', 'danger');
            return;
        }

        if (numericZipCode.length !== 8) {
            showToast('O CEP deve conter exatamente 8 dígitos numéricos.', 'danger');
            return;
        }

        const newCustomerPayload = {
            nome: fullName,
            email: emailAddress,
            celular: numericPhone,
            cpf: currentDocumentType === 'cpf' ? numericDocument : null,
            cnpj: currentDocumentType === 'cnpj' ? numericDocument : null,
            dataNascimento: birthDate,
            observacao: notes || null,
            cep: numericZipCode,
            logradouro: streetAddress,
            numero: addressNumber,
            complemento: complement || null,
            cidade: city,
            estado: stateAbbreviation
        };

        submitButton.disabled = true;
        submitButton.innerHTML = '<span class="spinner"></span> Cadastrando...';

        try {
            const apiResponse = await Auth.fetchWithAuth('/api/clientes', {
                method: 'POST',
                body: JSON.stringify(newCustomerPayload)
            });

            const responseData = await apiResponse.json();

            if (!apiResponse.ok) {
                if (responseData.errors) {
                    const firstErrorMessage = Object.values(responseData.errors)[0][0];
                    throw new Error(firstErrorMessage);
                }
                throw new Error(responseData.message || 'Erro ao cadastrar cliente.');
            }

            showToast(`Cliente ${responseData.nome} cadastrado com sucesso!`, 'success');
            customerForm.reset();
            document.getElementById('btnTogglePf').click();
            loadCustomers();
        } catch (error) {
            showToast(error.message, 'danger');
        } finally {
            submitButton.disabled = false;
            submitButton.innerHTML = 'Cadastrar Cliente';
        }
    });
}

// ==========================================
// CUSTOMER LISTING & SEARCH
// ==========================================
let searchDebounceTimer = null;

function setupSearchInput() {
    const searchInput = document.getElementById('inputSearch');
    if (!searchInput) return;

    searchInput.addEventListener('input', (inputEvent) => {
        clearTimeout(searchDebounceTimer);
        searchDebounceTimer = setTimeout(() => {
            loadCustomers(inputEvent.target.value.trim());
        }, 300);
    });
}

async function loadCustomers(searchTerm = '') {
    const tableBody = document.getElementById('clientesTableBody');
    const countBadge = document.getElementById('clientesCount');
    if (!tableBody) return;

    try {
        const endpointUrl = searchTerm ? `/api/clientes?busca=${encodeURIComponent(searchTerm)}` : '/api/clientes';
        const apiResponse = await Auth.fetchWithAuth(endpointUrl);
        
        if (!apiResponse.ok) {
            throw new Error('Falha ao carregar lista de clientes.');
        }

        const customerList = await apiResponse.json();
        
        if (countBadge) {
            countBadge.textContent = `${customerList.length} cliente(s)`;
        }

        if (customerList.length === 0) {
            tableBody.innerHTML = `
                <tr>
                    <td colspan="5" class="empty-state">
                        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
                            <path stroke-linecap="round" stroke-linejoin="round" d="M15 19.128a9.38 9.38 0 002.625.372 9.337 9.337 0 004.121-.952 4.125 4.125 0 00-7.533-2.493M15 19.128v-.003c0-1.113-.285-2.16-.786-3.07M15 19.128v.106A12.318 12.318 0 018.624 21c-2.331 0-4.512-.645-6.374-1.766l-.001-.109a6.375 6.375 0 0111.964-3.07M12 6.375a3.375 3.375 0 11-6.75 0 3.375 3.375 0 016.75 0zm8.25 2.25a2.625 2.625 0 11-5.25 0 2.625 2.625 0 015.25 0z" />
                        </svg>
                        <p>${searchTerm ? 'Nenhum cliente encontrado para este termo.' : 'Nenhum cliente cadastrado até o momento.'}</p>
                    </td>
                </tr>
            `;
            return;
        }

        tableBody.innerHTML = customerList.map(customer => {
            const formattedDocument = customer.cpf ? formatCpf(customer.cpf) : (customer.cnpj ? formatCnpj(customer.cnpj) : '—');
            const documentBadgeClass = customer.cpf ? 'cpf' : 'cnpj';
            const documentLabelType = customer.cpf ? 'CPF' : 'CNPJ';
            const formattedAddress = [customer.logradouro, customer.numero, customer.cidade, customer.estado].filter(Boolean).join(', ') || 'Não informado';

            return `
                <tr>
                    <td>
                        <div class="client-name">${escapeHtml(customer.nome)}</div>
                        <div class="client-email">${escapeHtml(customer.email)}</div>
                    </td>
                    <td>
                        <span class="badge-doc ${documentBadgeClass}">
                            <strong>${documentLabelType}:</strong> ${formattedDocument}
                        </span>
                    </td>
                    <td>${formatPhone(customer.celular)}</td>
                    <td style="color: var(--text-muted); font-size: 0.85rem;">${escapeHtml(formattedAddress)}</td>
                    <td style="text-align: right;">
                        <button class="action-btn" title="Excluir Cliente" onclick="deleteCustomer(${customer.id}, '${escapeHtml(customer.nome)}')">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                <path stroke-linecap="round" stroke-linejoin="round" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                            </svg>
                        </button>
                    </td>
                </tr>
            `;
        }).join('');
    } catch (error) {
        showToast(error.message, 'danger');
    }
}

// ==========================================
// DELETE CUSTOMER
// ==========================================
async function deleteCustomer(customerId, customerName) {
    if (!confirm(`Tem certeza que deseja excluir o cliente "${customerName}"?`)) {
        return;
    }

    try {
        const apiResponse = await Auth.fetchWithAuth(`/api/clientes/${customerId}`, {
            method: 'DELETE'
        });

        if (!apiResponse.ok) {
            throw new Error('Falha ao excluir cliente.');
        }

        showToast(`Cliente "${customerName}" removido com sucesso.`, 'success');
        loadCustomers();
    } catch (error) {
        showToast(error.message, 'danger');
    }
}

window.deleteCustomer = deleteCustomer;
window.deleteCliente = deleteCustomer; // backward compatibility alias

// ==========================================
// FORMATTING HELPERS
// ==========================================
function formatCpf(cpfValue) {
    if (!cpfValue || cpfValue.length !== 11) return cpfValue;
    return cpfValue.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4');
}

function formatCnpj(cnpjValue) {
    if (!cnpjValue || cnpjValue.length !== 14) return cnpjValue;
    return cnpjValue.replace(/^(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})/, '$1.$2.$3/$4-$5');
}

function formatPhone(phoneValue) {
    if (!phoneValue) return '—';
    const cleanDigits = phoneValue.replace(/\D/g, '');
    if (cleanDigits.length === 11) {
        return cleanDigits.replace(/^(\d{2})(\d{5})(\d{4})$/, '($1) $2-$3');
    }
    return phoneValue;
}

function escapeHtml(textToEscape) {
    if (!textToEscape) return '';
    const htmlEntityMap = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#39;'
    };
    return textToEscape.replace(/[&<>"']/g, character => htmlEntityMap[character] || character);
}
