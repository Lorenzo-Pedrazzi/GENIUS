// client_view.jsx — dashboard cliente (vista semplificata, sola lettura)

const { Btn, Icon, Tag, Dot } = window.EB_UI;
const { useState: cvUs, useMemo: cvUm } = React;

function ClientView({ cliente }) {
  const impianti = cvUm(() => window.EB_DATA.IMPIANTI.filter(i => i.clienteId === cliente.id), [cliente.id]);
  const licenze = cvUm(() => window.EB_DATA.LICENZE_DI_CLIENTE(cliente.id), [cliente.id]);
  const [selImp, setSelImp] = cvUs(impianti[0]?.id);

  const inScadenza = licenze.filter(l => {
    const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza);
    return g <= 90 && g >= 0;
  });
  const nonPagate = licenze.filter(l => !l.pagato);
  const onlineCount = impianti.filter(i => i.online).length;

  return (
    <div className="eb-page" style={{ padding: 14, flex: 1 }}>
      <div className="eb-page__inner">
        <div className="eb-page__hd">
          <div>
            <h1>Benvenuto, {cliente.ragSoc}</h1>
            <p>Vista riservata · {impianti.length} impianti · {licenze.length} licenze</p>
          </div>
          <div className="eb-page__actions">
            <Tag kind="ok">Account verificato</Tag>
            <Btn kind="ghost" icon={<Icon name="mail" size={12}/>}>Contatta supporto</Btn>
          </div>
        </div>

        {/* ALERT BANNERS */}
        {(inScadenza.length > 0 || nonPagate.length > 0) && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 10, marginBottom: 22 }}>
            {inScadenza.length > 0 && (
              <div style={{
                padding: '14px 18px', borderRadius: 'var(--r-md)',
                background: 'var(--warn-soft)', color: '#92400e',
                display: 'flex', alignItems: 'center', gap: 14,
                border: '1px solid #fcd34d',
              }}>
                <span style={{ fontSize: 20 }}>⚠️</span>
                <div style={{ flex: 1 }}>
                  <div style={{ fontWeight: 700, fontSize: 13.5 }}>
                    {inScadenza.length} {inScadenza.length === 1 ? 'licenza' : 'licenze'} in scadenza nei prossimi 90 giorni
                  </div>
                  <div style={{ fontSize: 12, marginTop: 2, opacity: .85 }}>
                    {inScadenza.map(l => `${l.tipo} (${window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza)}g)`).join(' · ')}
                  </div>
                </div>
                <Btn kind="ghost">Rinnova ora</Btn>
              </div>
            )}
            {nonPagate.length > 0 && (
              <div style={{
                padding: '14px 18px', borderRadius: 'var(--r-md)',
                background: 'var(--err-soft)', color: '#991b1b',
                display: 'flex', alignItems: 'center', gap: 14,
                border: '1px solid #fca5a5',
              }}>
                <span style={{ fontSize: 20 }}>💳</span>
                <div style={{ flex: 1 }}>
                  <div style={{ fontWeight: 700, fontSize: 13.5 }}>
                    {nonPagate.length} {nonPagate.length === 1 ? 'pagamento in sospeso' : 'pagamenti in sospeso'}
                  </div>
                  <div style={{ fontSize: 12, marginTop: 2, opacity: .85 }}>
                    Totale dovuto: € {nonPagate.reduce((a,b) => a+b.prezzo, 0).toLocaleString('it-IT')}
                  </div>
                </div>
                <Btn kind="ghost">Vedi fatture</Btn>
              </div>
            )}
          </div>
        )}

        {/* KPI riassunti */}
        <div className="eb-stat-strip">
          <div className="eb-stat-strip__cell">
            <div className="eb-stat-strip__lbl">Impianti totali</div>
            <div className="eb-stat-strip__val">{impianti.length}</div>
          </div>
          <div className="eb-stat-strip__cell">
            <div className="eb-stat-strip__lbl">Online ora</div>
            <div className="eb-stat-strip__val">{onlineCount}<small>/{impianti.length}</small></div>
          </div>
          <div className="eb-stat-strip__cell">
            <div className="eb-stat-strip__lbl">Licenze attive</div>
            <div className="eb-stat-strip__val">{licenze.filter(l => l.stato === 'attiva').length}</div>
          </div>
          <div className="eb-stat-strip__cell">
            <div className="eb-stat-strip__lbl">In scadenza ≤90g</div>
            <div className="eb-stat-strip__val" style={{ color: inScadenza.length > 0 ? 'var(--warn)' : 'inherit' }}>{inScadenza.length}</div>
          </div>
        </div>

        {/* IMPIANTI */}
        <h2 style={{ margin: '8px 0 12px', fontSize: 16, fontWeight: 600 }}>I miei impianti</h2>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(260px, 1fr))', gap: 12, marginBottom: 28 }}>
          {impianti.map(i => {
            const ll = window.EB_DATA.LICENZE_DI_IMPIANTO(i.id);
            const active = selImp === i.id;
            return (
              <button key={i.id}
                onClick={() => setSelImp(i.id)}
                style={{
                  textAlign: 'left', padding: 16, cursor: 'pointer',
                  background: active ? 'var(--primary-soft)' : 'var(--surface)',
                  border: `1px solid ${active ? 'var(--primary)' : 'var(--line-2)'}`,
                  borderRadius: 'var(--r-md)',
                  boxShadow: 'var(--shadow-sm)',
                }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: 10 }}>
                  <strong style={{ fontSize: 14 }}>{i.nome}</strong>
                  <Dot status={i.online ? 'ok' : 'err'} size={9}/>
                </div>
                <div style={{ fontSize: 11.5, color: 'var(--fg-3)', marginBottom: 12 }}>{i.plcTipo}</div>
                <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap' }}>
                  <Tag kind={i.online ? 'ok' : 'err'}>{i.online ? 'online' : 'offline'}</Tag>
                  <Tag kind="mute">{ll.length} {ll.length === 1 ? 'licenza' : 'licenze'}</Tag>
                </div>
              </button>
            );
          })}
        </div>

        {/* LICENZE */}
        <h2 style={{ margin: '8px 0 12px', fontSize: 16, fontWeight: 600 }}>Licenze attive</h2>
        <div className="eb-tbl-wrap">
          <table className="eb-tbl">
            <thead><tr>
              <th>Licenza</th><th>Tipo</th><th>Copertura</th><th>Moduli</th>
              <th>Scadenza</th><th>Stato</th><th>Pagamento</th>
            </tr></thead>
            <tbody>
              {licenze.map(l => {
                const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza);
                return (
                  <tr key={l.id}>
                    <td><b>{l.id}</b></td>
                    <td><span className="eb-pill">{l.tipo}</span></td>
                    <td>{l.copertura}</td>
                    <td style={{ fontSize: 11 }}>{l.moduli.join(', ')}</td>
                    <td>
                      {l.dataScadenza}
                      <span style={{ marginLeft: 8, fontSize: 10.5, color: g < 90 ? 'var(--warn)' : 'var(--fg-3)', fontWeight: 600 }}>
                        +{g}g
                      </span>
                    </td>
                    <td>
                      <span className={`eb-pill ${l.stato === 'attiva' ? 'eb-pill--ok' : 'eb-pill--warn'}`}>{l.stato}</span>
                    </td>
                    <td>
                      <span className={`eb-pill ${l.pagato ? 'eb-pill--ok' : 'eb-pill--err'}`}>
                        {l.pagato ? '✓ pagato' : '✕ non saldato'}
                      </span>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}

window.EB_CLIENT = { ClientView };
