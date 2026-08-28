const api = '/api';
const $ = id => document.getElementById(id);
const AUTH_STORAGE_KEY = 'atapi_token_v2';
let token = localStorage.getItem(AUTH_STORAGE_KEY) || '';
let cache = { clientes: [], agencias: [], carteiras: [], contas: [] };

function showApp(show){
  $('loginScreen').classList.toggle('hidden', show);
  $('appShell').classList.toggle('hidden', !show);
}
function setAuthToken(value){ token=value; localStorage.setItem(AUTH_STORAGE_KEY, token); }
function clearAuthToken(){ token=''; localStorage.removeItem(AUTH_STORAGE_KEY); }

async function request(url, options = {}) {
  const headers = { 'Content-Type': 'application/json', ...(options.headers || {}) };
  if (token) headers.Authorization = `Bearer ${token}`;
  const res = await fetch(api + url, { ...options, headers });
  const text = await res.text();
  let data = null; try { data = text ? JSON.parse(text) : null; } catch { data = text; }
  if (res.status === 401) {
    clearAuthToken();
    showApp(false);
    $('loginError').textContent = 'Sessão expirada. Faça login novamente.';
    throw new Error('Sessão expirada.');
  }
  if (!res.ok) throw new Error(typeof data === 'string' ? data : (data?.mensagem || data?.title || JSON.stringify(data)));
  return data;
}
function money(v){return Number(v||0).toLocaleString('pt-BR',{style:'currency',currency:'BRL'});}
function statusPill(s){const cls=s==='Aprovado'?'ok':s==='Reprovado'?'bad':'pending';return `<span class="pill ${cls}">${s}</span>`;}
function toast(msg){$('toast').textContent=msg;$('toast').classList.add('show');setTimeout(()=>$('toast').classList.remove('show'),2800);}
function showView(id){document.querySelectorAll('.view').forEach(x=>x.classList.remove('active'));$(id).classList.add('active');document.querySelectorAll('.nav-btn').forEach(x=>x.classList.toggle('active',x.dataset.view===id));loadData();}

document.querySelectorAll('.nav-btn').forEach(b=>b.onclick=()=>showView(b.dataset.view));

function showAuthTab(tab){
  $('loginError').textContent = '';
  const login = tab === 'login';
  $('loginPanel').classList.toggle('hidden', !login);
  $('registerPanel').classList.toggle('hidden', login);
  $('tabLogin').classList.toggle('active', login);
  $('tabRegister').classList.toggle('active', !login);
}

async function authenticate(endpoint, body){
  const res = await fetch(`/api/auth/${endpoint}`, {
    method:'POST',
    headers:{'Content-Type':'application/json'},
    body:JSON.stringify(body)
  });
  const text = await res.text();
  let data = null; try { data = text ? JSON.parse(text) : null; } catch { data = text; }
  if (!res.ok) throw new Error(data?.mensagem || data?.title || 'Não foi possível concluir a autenticação.');
  return data;
}

$('loginForm').onsubmit = async e => {
  e.preventDefault();
  $('loginError').textContent = '';
  try {
    const data = await authenticate('login', { email: $('loginEmail').value, senha: $('loginSenha').value });
    setAuthToken(data.token);
    $('userBadge').textContent = data.usuario;
    showApp(true);
    await loadData();
  } catch (err) {
    $('loginError').textContent = err.message;
  }
};

$('registerForm').onsubmit = async e => {
  e.preventDefault();
  $('loginError').textContent = '';
  try {
    const data = await authenticate('registrar', {
      nome: $('registerNome').value,
      email: $('registerEmail').value,
      senha: $('registerSenha').value,
      confirmarSenha: $('registerConfirmar').value
    });
    setAuthToken(data.token);
    $('userBadge').textContent = data.usuario;
    showApp(true);
    toast('Conta criada com sucesso.');
    await loadData();
  } catch (err) {
    $('loginError').textContent = err.message;
  }
};

async function logout(){
  clearAuthToken();
  showApp(false);
  $('loginSenha').value='';
}

async function loadData(){
  if (!token) return;
  try {
    cache.agencias = await request('/agencias');
    cache.clientes = await request('/clientes');
    cache.carteiras = await request('/carteiras');
    cache.contas = await request('/contas');
    renderAll();
    const mov = await request('/movimentacoes'); renderMov(mov);
  } catch(e){ if (token) toast('Erro ao carregar API: '+e.message); }
}
function renderAll(){
  $('stats').innerHTML = `<div class="stat"><small>Clientes</small><strong>${cache.clientes.length}</strong></div><div class="stat"><small>Agências</small><strong>${cache.agencias.length}</strong></div><div class="stat"><small>Contas</small><strong>${cache.contas.length}</strong></div><div class="stat"><small>Saldo total</small><strong>${money(cache.contas.reduce((s,c)=>s+Number(c.saldo),0))}</strong></div>`;
  $('clientesTable').innerHTML = cache.clientes.map(c=>`<tr><td>${c.id}</td><td><b>${c.nome}</b></td><td>${c.cpf}</td><td>${c.agencia}</td><td>${c.contaId??'—'}</td><td>${money(c.saldo)}</td><td>${statusPill(c.status)}</td></tr>`).join('') || '<tr><td colspan="7">Nenhum cliente.</td></tr>';
  $('agenciasTable').innerHTML = cache.agencias.map(a=>`<tr><td>${a.id}</td><td><b>${a.numero}</b></td><td>${a.cidade}</td><td>${a.siglaEstado}</td><td><button class="action danger" onclick="deleteAgencia(${a.id})">Excluir</button></td></tr>`).join('') || '<tr><td colspan="5">Nenhuma agência.</td></tr>';
  $('carteirasTable').innerHTML = cache.carteiras.map(c=>`<tr><td>${c.id}</td><td><b>${c.nome}</b></td><td>${money(c.aporteInicial)}</td><td><button class="action danger" onclick="deleteCarteira(${c.id})">Excluir</button></td></tr>`).join('') || '<tr><td colspan="4">Nenhuma carteira.</td></tr>';
  $('contasTable').innerHTML = cache.contas.map(c=>`<tr><td>${c.id}</td><td><b>${c.numero}</b></td><td>${c.cliente}</td><td>${money(c.saldo)}</td><td>${statusPill(c.status)}</td><td><button class="action" onclick="setStatus(${c.id},'Aprovado')">Aprovar</button><button class="action" onclick="setStatus(${c.id},'Reprovado')">Reprovar</button></td></tr>`).join('') || '<tr><td colspan="6">Nenhuma conta.</td></tr>';
  const opts=cache.contas.map(c=>`<option value="${c.id}">${c.numero} · ${c.cliente} · ${money(c.saldo)}</option>`).join('');$('pixOrigem').innerHTML=opts;$('loanConta').innerHTML=opts;
}
function renderMov(m){$('movTable').innerHTML=m.slice(0,20).map(x=>`<tr><td>${new Date(x.data).toLocaleString('pt-BR')}</td><td>${x.conta}</td><td>${x.tipo}</td><td>${x.descricao}</td><td>${money(x.valor)}</td></tr>`).join('') || '<tr><td colspan="5">Nenhuma movimentação.</td></tr>';}

async function setStatus(id,status){try{await request(`/contas/${id}/status`,{method:'PATCH',body:JSON.stringify({status})});toast('Status atualizado.');loadData();}catch(e){toast(e.message)}}
async function deleteAgencia(id){if(!confirm('Excluir esta agência?'))return;try{await request(`/agencias/${id}`,{method:'DELETE'});toast('Agência excluída.');loadData();}catch(e){toast(e.message)}}
async function deleteCarteira(id){if(!confirm('Excluir esta carteira?'))return;try{await request(`/carteiras/${id}`,{method:'DELETE'});toast('Carteira excluída.');loadData();}catch(e){toast(e.message)}}

function openModal(type){
  const titles={cliente:'Novo cliente',agencia:'Nova agência',carteira:'Nova carteira',conta:'Abertura de conta digital'};
  $('modalTitle').textContent=titles[type]; const form=$('modalForm');
  if(type==='cliente') form.innerHTML=`<label>Nome<input name="nome" required></label><label>CPF<input name="cpf" maxlength="14" required></label><label>Agência<select name="agenciaId" required>${cache.agencias.map(a=>`<option value="${a.id}">${a.numero} · ${a.cidade}/${a.siglaEstado}</option>`).join('')}</select></label><button class="primary">Cadastrar cliente</button>`;
  if(type==='agencia') form.innerHTML=`<label>Número<input name="numero" type="number" min="1" required></label><label>Cidade<input name="cidade" required></label><label>Sigla do estado<input name="siglaEstado" maxlength="2" required></label><button class="primary">Cadastrar agência</button>`;
  if(type==='carteira') form.innerHTML=`<label>Nome<input name="nome" placeholder="Agro, Varejo, Atacado..." required></label><label>Aporte inicial<input name="aporteInicial" type="number" min="0" step="0.01" value="1000000" required></label><button class="primary">Cadastrar carteira</button>`;
  if(type==='conta') form.innerHTML=`<label>Cliente<select name="clienteId" required>${cache.clientes.filter(c=>!c.contaId).map(c=>`<option value="${c.id}">${c.nome} · ${c.cpf}</option>`).join('')}</select></label><label>Número da conta<input name="numero" placeholder="000123-4" required></label><button class="primary">Enviar para análise</button><small>R01: a nova conta inicia como <b>Em Análise</b>.</small>`;
  form.dataset.type=type; form.onsubmit=submitModal; $('modal').classList.add('show');
}
function closeModal(){$('modal').classList.remove('show')}
async function submitModal(ev){ev.preventDefault();const f=new FormData(ev.target);const type=ev.target.dataset.type;try{
  if(type==='cliente') await request('/clientes',{method:'POST',body:JSON.stringify({nome:f.get('nome'),cpf:f.get('cpf'),agenciaId:Number(f.get('agenciaId'))})});
  if(type==='agencia') await request('/agencias',{method:'POST',body:JSON.stringify({numero:Number(f.get('numero')),cidade:f.get('cidade'),siglaEstado:f.get('siglaEstado')})});
  if(type==='carteira') await request('/carteiras',{method:'POST',body:JSON.stringify({nome:f.get('nome'),aporteInicial:Number(f.get('aporteInicial'))})});
  if(type==='conta') await request('/contas',{method:'POST',body:JSON.stringify({clienteId:Number(f.get('clienteId')),numero:f.get('numero')})});
  closeModal();toast('Operação concluída.');loadData();
}catch(e){toast(e.message)}}

$('pixForm').onsubmit=async e=>{e.preventDefault();try{const r=await request('/pix',{method:'POST',body:JSON.stringify({contaOrigemId:Number($('pixOrigem').value),chaveDestino:$('pixDestino').value,valor:Number($('pixValor').value)})});toast(r.mensagem);e.target.reset();loadData();}catch(e){toast(e.message)}};
$('loanForm').onsubmit=async e=>{e.preventDefault();try{const r=await request('/emprestimos',{method:'POST',body:JSON.stringify({contaId:Number($('loanConta').value),valor:Number($('loanValor').value),juros:Number($('loanJuros').value),numeroParcelas:Number($('loanParcelas').value)})});toast(`Empréstimo aprovado. Total: ${money(r.valorTotal)}`);e.target.reset();loadData();}catch(e){toast(e.message)}};

async function bootstrap(){
  if(!token){ showApp(false); return; }
  try{
    const me = await request('/auth/me');
    $('userBadge').textContent = me.nome || me.usuario || 'Usuário';
    showApp(true);
    await loadData();
  }catch{
    clearAuthToken();
    showApp(false);
  }
}
bootstrap();
