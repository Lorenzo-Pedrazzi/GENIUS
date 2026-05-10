// app.jsx — root app
const { TopBar, Btn, Icon, Overlay } = window.EB_UI;
const { AuthPage } = window.EB_AUTH;
const { Dashboard } = window.EB_DASHBOARD;
const { UtentiPage, LogPage } = window.EB_PAGES;
const { OperationsPage } = window.EB_OPS;
const { ClientView } = window.EB_CLIENT;
const { useState: aUs } = React;

const TWEAK_DEFAULTS = /*EDITMODE-BEGIN*/{
  "density": "comfortable",
  "palette": "ink",
  "kpis": ["plc", "eb", "ass", "backup", "files", "api"]
}/*EDITMODE-END*/;

function KpiStudioOverlay({ open, onClose, selected, onChange }) {
  const cat = window.EB_DATA.KPI_CATALOG;
  const groups = [...new Set(cat.map(k => k.group))];
  const toggle = (id) => {
    const next = selected.includes(id) ? selected.filter(x => x !== id) : [...selected, id];
    onChange(next);
  };
  return (
    <Overlay open={open} onClose={onClose} size="md" title="Personalizza KPI dashboard"
      subtitle="Scegli quali blocchi mostrare nelle colonne laterali. Ogni utente admin può configurare la propria vista.">
      <div style={{ padding: 4 }}>
        {groups.map(g => (
          <div key={g} style={{ marginBottom: 18 }}>
            <div style={{
              fontSize: 10, fontFamily: 'var(--mono)', textTransform: 'uppercase',
              letterSpacing: '.1em', color: 'var(--fg-3)', marginBottom: 8,
            }}>
              ◇ {g}
            </div>
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 8 }}>
              {cat.filter(k => k.group === g).map(k => {
                const on = selected.includes(k.id);
                return (
                  <button key={k.id} onClick={() => toggle(k.id)}
                    style={{
                      padding: '12px 14px', textAlign: 'left', cursor: 'default',
                      background: on ? 'var(--primary-soft)' : 'var(--surface)',
                      border: `1px solid ${on ? 'var(--primary)' : 'var(--line-2)'}`,
                      borderRadius: 'var(--r-md)',
                      display: 'flex', alignItems: 'center', gap: 12,
                    }}>
                    <span style={{
                      width: 18, height: 18, borderRadius: 5,
                      background: on ? 'var(--primary)' : 'transparent',
                      border: `1.5px solid ${on ? 'var(--primary)' : 'var(--line-2)'}`,
                      color: '#fff', display: 'inline-flex', alignItems: 'center', justifyContent: 'center',
                      fontSize: 11, fontWeight: 700,
                    }}>{on ? '✓' : ''}</span>
                    <div>
                      <div style={{ fontSize: 13, fontWeight: 600 }}>{k.lbl}</div>
                      <div style={{ fontSize: 10.5, color: 'var(--fg-3)', marginTop: 2 }}>
                        {on ? 'visibile in dashboard' : 'nascosto'}
                      </div>
                    </div>
                  </button>
                );
              })}
            </div>
          </div>
        ))}
        <div style={{
          display: 'flex', justifyContent: 'space-between', alignItems: 'center',
          padding: '14px 0 4px', borderTop: '1px solid var(--line)',
        }}>
          <div style={{ fontSize: 11.5, color: 'var(--fg-3)' }}>
            <b style={{ color: 'var(--fg)' }}>{selected.length}</b> di {cat.length} KPI selezionati
          </div>
          <div style={{ display: 'flex', gap: 8 }}>
            <Btn kind="ghost" onClick={() => onChange(cat.filter(k => k.default).map(k => k.id))}>Ripristina</Btn>
            <Btn kind="primary" onClick={onClose} icon={<Icon name="arrow" size={12}/>}>Applica</Btn>
          </div>
        </div>
      </div>
    </Overlay>
  );
}

function App() {
  const [t, setTweak] = useTweaks(TWEAK_DEFAULTS);
  const [user, setUser] = aUs(null);
  const [page, setPage] = aUs('dashboard');
  const [showKpiStudio, setShowKpiStudio] = aUs(false);

  // dashboard state
  const [tab, setTab] = aUs('clienti');
  const [selCliente, setSelCliente] = aUs(null);
  const [selImpianto, setSelImpianto] = aUs(window.EB_DATA.IMPIANTI[2]);
  const [selLicenza, setSelLicenza] = aUs(null);

  React.useEffect(() => {
    document.documentElement.dataset.density = t.density;
    document.documentElement.dataset.palette = t.palette;
  }, [t.density, t.palette]);

  React.useEffect(() => {
    if (user?.ruolo === 'Cliente') setPage('cliente');
    else if (page === 'cliente') setPage('dashboard');
  }, [user?.ruolo]);

  if (!user) return <AuthPage onLogin={setUser}/>;

  const isCliente = user.ruolo === 'Cliente';
  const clienteSelf = isCliente ? window.EB_DATA.CLIENTI.find(c => c.id === user.clienteId) : null;

  return (
    <div className="eb-app">
      <TopBar utente={user} page={page} onNav={setPage} onLogout={() => setUser(null)}
        onKpiCustomize={() => setShowKpiStudio(true)}/>
      <main className="eb-main">
        {isCliente && page === 'cliente' && clienteSelf && <ClientView cliente={clienteSelf}/>}
        {!isCliente && page === 'dashboard' && (
          <Dashboard
            clienti={window.EB_DATA.CLIENTI}
            impianti={window.EB_DATA.IMPIANTI}
            kpis={t.kpis}
            tab={tab} setTab={setTab}
            selCliente={selCliente} setSelCliente={setSelCliente}
            selImpianto={selImpianto} setSelImpianto={setSelImpianto}
            selLicenza={selLicenza} setSelLicenza={setSelLicenza}
          />
        )}
        {!isCliente && page === 'operations' && (
          <OperationsPage onNavToImpianto={(imp) => {
            setSelImpianto(imp);
            setSelLicenza(null);
            setTab('impianti');
            setPage('dashboard');
          }}/>
        )}
        {!isCliente && page === 'utenti' && <UtentiPage/>}
        {!isCliente && page === 'log' && <LogPage/>}
      </main>

      <KpiStudioOverlay open={showKpiStudio} onClose={() => setShowKpiStudio(false)}
        selected={t.kpis} onChange={(v) => setTweak('kpis', v)}/>

      <TweaksPanel>
        <TweakSection label="Densità"/>
        <TweakRadio label="Spaziatura" value={t.density}
          options={['compact', 'comfortable']}
          onChange={(v) => setTweak('density', v)}/>
        <TweakSection label="Palette"/>
        <TweakRadio label="Tema" value={t.palette}
          options={['ink', 'dark', 'blueprint']}
          onChange={(v) => setTweak('palette', v)}/>
        <TweakSection label="Dashboard KPI"/>
        <div style={{ padding: '0 4px', fontSize: 11, color: 'var(--fg-3)', marginBottom: 8 }}>
          {t.kpis.length} di {window.EB_DATA.KPI_CATALOG.length} blocchi visibili
        </div>
        <Btn kind="ghost" full onClick={() => setShowKpiStudio(true)} icon={<Icon name="dash" size={11}/>}>
          Apri KPI Studio
        </Btn>
      </TweaksPanel>
    </div>
  );
}

ReactDOM.createRoot(document.getElementById('root')).render(<App/>);
