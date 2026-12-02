const API_BASE = '/api';

document.addEventListener('DOMContentLoaded', () => {
    atualizarEstadoInterface();
    carregarCategorias();

    document.getElementById('formLogin').addEventListener('submit', fazerLogin);
    document.getElementById('formCadastro').addEventListener('submit', cadastrarCliente);
    document.getElementById('formProduto').addEventListener('submit', salvarProduto);

    const { token, role } = obterSessao();
    if (token && (role === 'Admin' || role === 'Cliente')) {
        carregarProdutos();
    }
});

function mostrarAba(aba) {
    const boxLogin = document.getElementById('boxLogin');
    const boxCadastro = document.getElementById('boxCadastro');
    const btnAbaLogin = document.getElementById('btnAbaLogin');
    const btnAbaCadastro = document.getElementById('btnAbaCadastro');

    if (aba === 'cadastro') {
        boxCadastro.classList.remove('d-none');
        boxLogin.classList.add('d-none');
        btnAbaCadastro.className = 'btn btn-sm btn-mellark';
        btnAbaLogin.className = 'btn btn-sm btn-outline-warning';
    } else {
        boxLogin.classList.remove('d-none');
        boxCadastro.classList.add('d-none');
        btnAbaLogin.className = 'btn btn-sm btn-mellark';
        btnAbaCadastro.className = 'btn btn-sm btn-outline-warning';
    }
}

function obterSessao() {
    return {
        token: localStorage.getItem('mellark_token'),
        usuario: localStorage.getItem('mellark_usuario'),
        role: localStorage.getItem('mellark_role')
    };
}

function atualizarEstadoInterface() {
    const { token, usuario, role } = obterSessao();
    const badge = document.getElementById('badgePerfil');
    const btnLogout = document.getElementById('btnLogout');
    const cardAcesso = document.getElementById('cardAcesso');
    const avisoVisitante = document.getElementById('avisoVisitante');
    const cardFormProduto = document.getElementById('cardFormProduto');
    const secaoProdutos = document.getElementById('secaoProdutos');

    const logadoComoMembro = Boolean(token) && (role === 'Admin' || role === 'Cliente');

    if (logadoComoMembro) {
        badge.textContent = `${usuario} (${role})`;
        badge.className = role === 'Admin' ? 'badge bg-warning text-dark' : 'badge bg-info text-dark';
        btnLogout.classList.remove('d-none');
        cardAcesso.classList.add('d-none');
        avisoVisitante.classList.add('d-none');
        secaoProdutos.classList.remove('d-none');

        if (role === 'Admin') {
            cardFormProduto.classList.remove('d-none');
        } else {
            cardFormProduto.classList.add('d-none');
        }
    } else {
        badge.textContent = 'Visitante';
        badge.className = 'badge bg-secondary';
        btnLogout.classList.add('d-none');
        cardAcesso.classList.remove('d-none');
        avisoVisitante.classList.remove('d-none');
        cardFormProduto.classList.add('d-none');
        secaoProdutos.classList.add('d-none');
        document.getElementById('listaProdutos').innerHTML = '';
    }
}

function mostrarAlerta(mensagem, tipo = 'success') {
    const alerta = document.getElementById('alertaGlobal');
    alerta.textContent = mensagem;
    alerta.className = `alert alert-${tipo}`;
    alerta.classList.remove('d-none');
    setTimeout(() => alerta.classList.add('d-none'), 4000);
}

async function fazerLogin(event) {
    event.preventDefault();
    const nomeUsuario = document.getElementById('loginUsuario').value.trim();
    const senha = document.getElementById('loginSenha').value;

    try {
        const resposta = await fetch(`${API_BASE}/Auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ nomeUsuario, senha })
        });

        const dados = await resposta.json();
        if (!resposta.ok) {
            mostrarAlerta(dados.mensagem || 'Falha no login.', 'danger');
            return;
        }

        localStorage.setItem('mellark_token', dados.token);
        localStorage.setItem('mellark_usuario', dados.usuario);
        localStorage.setItem('mellark_role', dados.role);

        document.getElementById('formLogin').reset();
        atualizarEstadoInterface();
        await carregarProdutos();
        mostrarAlerta(`Bem-vindo(a) à Padaria Mellark, ${dados.usuario}!`);
    } catch {
        mostrarAlerta('Erro ao conectar com a API.', 'danger');
    }
}

async function cadastrarCliente(event) {
    event.preventDefault();
    const nomeUsuario = document.getElementById('cadastroUsuario').value.trim();
    const senha = document.getElementById('cadastroSenha').value;

    try {
        const resposta = await fetch(`${API_BASE}/Auth/registrar`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ nomeUsuario, senha })
        });

        const dados = await resposta.json().catch(() => ({}));
        if (!resposta.ok) {
            mostrarAlerta(dados.mensagem || 'Não foi possível criar a conta.', 'danger');
            return;
        }

        document.getElementById('formCadastro').reset();
        document.getElementById('loginUsuario').value = nomeUsuario;
        mostrarAba('login');
        mostrarAlerta(dados.mensagem || 'Conta de cliente criada! Agora faça login.', 'success');
    } catch {
        mostrarAlerta('Erro ao conectar com a API para cadastrar cliente.', 'danger');
    }
}

function fazerLogout() {
    localStorage.removeItem('mellark_token');
    localStorage.removeItem('mellark_usuario');
    localStorage.removeItem('mellark_role');
    limparFormulario();
    atualizarEstadoInterface();
    mostrarAlerta('Sessão encerrada.', 'info');
}

async function carregarCategorias() {
    try {
        const resposta = await fetch(`${API_BASE}/Categoria`);
        if (!resposta.ok) return;

        const categorias = await resposta.json();
        const select = document.getElementById('produtoCategoriaId');
        select.innerHTML = categorias
            .map(c => `<option value="${c.id}">${c.nome}</option>`)
            .join('');
    } catch {
        console.error('Erro ao carregar categorias.');
    }
}

async function carregarProdutos() {
    const { token, role } = obterSessao();
    if (!token || (role !== 'Admin' && role !== 'Cliente')) {
        atualizarEstadoInterface();
        return;
    }

    const container = document.getElementById('listaProdutos');

    try {
        const resposta = await fetch(`${API_BASE}/Produtos`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        const produtos = await resposta.json();

        if (!produtos.length) {
            container.innerHTML = '<p class="text-muted">Nenhum produto cadastrado na Padaria Mellark ainda.</p>';
            return;
        }

        container.innerHTML = produtos.map(p => {
            const nomeCategoria = p.categoriaNome
                || (p.categoriaId === 1 ? 'Pães de Panem' : p.categoriaId === 2 ? 'Bolos da Capital' : 'Padaria Mellark');

            return `
                <div class="col-md-4">
                    <div class="card card-mellark h-100">
                        <div class="card-body d-flex flex-column justify-content-between">
                            <div>
                                <div class="d-flex justify-content-between align-items-start mb-2">
                                    <h5 class="card-title mb-0">${p.nome}</h5>
                                    <span class="badge badge-distrito">${nomeCategoria}</span>
                                </div>
                                <p class="small text-warning mb-2">Categoria: <strong>${nomeCategoria}</strong></p>
                                <p class="card-text">${p.sabor || 'Receita especial da Padaria Mellark.'}</p>
                                ${p.referenciaDistrito ? `<p class="small text-secondary mb-0">Referência: ${p.referenciaDistrito}</p>` : ''}
                            </div>
                            <div>
                                <div class="d-flex justify-content-between align-items-center mt-3">
                                    <span class="fw-bold text-warning">R$ ${Number(p.preco).toFixed(2)}</span>
                                    <span class="small">Estoque: ${p.estoque}</span>
                                </div>
                                ${role === 'Admin' ? `
                                    <div class="d-flex gap-2 mt-3">
                                        <button class="btn btn-sm btn-outline-warning w-50" onclick="editarProduto(${p.id})">Editar</button>
                                        <button class="btn btn-sm btn-outline-danger w-50" onclick="excluirProduto(${p.id})">Excluir</button>
                                    </div>
                                ` : ''}
                            </div>
                        </div>
                    </div>
                </div>
            `;
        }).join('');
    } catch {
        container.innerHTML = '<p class="text-danger">Não foi possível carregar os produtos.</p>';
    }
}

async function salvarProduto(event) {
    event.preventDefault();
    const { token } = obterSessao();
    const id = document.getElementById('produtoId').value;

    const payload = {
        id: id ? Number(id) : 0,
        nome: document.getElementById('produtoNome').value.trim(),
        sabor: document.getElementById('produtoSabor').value.trim(),
        categoriaId: Number(document.getElementById('produtoCategoriaId').value),
        preco: Number(document.getElementById('produtoPreco').value),
        estoque: Number(document.getElementById('produtoEstoque').value),
        referenciaDistrito: document.getElementById('produtoDistrito').value.trim(),
        ativo: true
    };

    const url = id ? `${API_BASE}/Produtos/${id}` : `${API_BASE}/Produtos`;
    const metodo = id ? 'PUT' : 'POST';

    try {
        const resposta = await fetch(url, {
            method: metodo,
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify(payload)
        });

        if (!resposta.ok) {
            const erro = await resposta.json().catch(() => ({}));
            mostrarAlerta(erro.mensagem || 'Erro ao salvar produto.', 'danger');
            return;
        }

        limparFormulario();
        carregarProdutos();
        mostrarAlerta(id ? 'Produto atualizado com sucesso!' : 'Produto cadastrado com sucesso!');
    } catch {
        mostrarAlerta('Erro de comunicação ao salvar produto.', 'danger');
    }
}

async function editarProduto(id) {
    const { token } = obterSessao();
    try {
        const resposta = await fetch(`${API_BASE}/Produtos/${id}`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (!resposta.ok) return;

        const p = await resposta.json();
        document.getElementById('produtoId').value = p.id;
        document.getElementById('produtoNome').value = p.nome;
        document.getElementById('produtoSabor').value = p.sabor;
        document.getElementById('produtoCategoriaId').value = p.categoriaId;
        document.getElementById('produtoPreco').value = p.preco;
        document.getElementById('produtoEstoque').value = p.estoque;
        document.getElementById('produtoDistrito').value = p.referenciaDistrito;

        document.getElementById('tituloFormProduto').textContent = `Editando: ${p.nome}`;
        document.getElementById('btnCancelarEdicao').classList.remove('d-none');
        window.scrollTo({ top: 0, behavior: 'smooth' });
    } catch {
        mostrarAlerta('Erro ao carregar dados para edição.', 'danger');
    }
}

async function excluirProduto(id) {
    if (!confirm('Deseja realmente remover este item da Padaria Mellark?')) return;

    const { token } = obterSessao();
    try {
        const resposta = await fetch(`${API_BASE}/Produtos/${id}`, {
            method: 'DELETE',
            headers: { 'Authorization': `Bearer ${token}` }
        });

        if (!resposta.ok) {
            mostrarAlerta('Não foi possível excluir o produto.', 'danger');
            return;
        }

        carregarProdutos();
        mostrarAlerta('Produto removido com sucesso!');
    } catch {
        mostrarAlerta('Erro ao excluir produto.', 'danger');
    }
}

function limparFormulario() {
    document.getElementById('formProduto').reset();
    document.getElementById('produtoId').value = '';
    document.getElementById('tituloFormProduto').textContent = 'Novo Produto — Padaria Mellark';
    document.getElementById('btnCancelarEdicao').classList.add('d-none');
}