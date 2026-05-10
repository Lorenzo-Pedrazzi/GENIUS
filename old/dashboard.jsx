// dashboard.jsx — pannello dashboard principale

const { Btn, Icon, Tag, Dot } = window.EB_UI;
const {
  AnagraficaOverlay, VersioniOverlay, BackupOverlay,
  AssistenzeOverlay, SollecitiStoricoOverlay,
  MailSollecitoOverlay, FilesOverlay,
} = window.EB_OVERLAYS;
const { useState: dUs, useEffect: dUe, useMemo: dUm } = React;

function Sidebar({ tab, setTab, clienti, impianti, selCliente, setSelCliente, selImpianto, setSelImpianto, selLicenza, setSelLicenza }) {
  const [q, setQ] = dUs('');
  const matched = dUm(() => {
    const f = q.toLowerCase();
    if (tab === 'clienti') {
      return clienti.filter(c => !f || c.ragSoc.toLowerCase().includes(f) || c.citta.toLowerCase().includes(f));
    }
    return impianti.filter(i => {
      const cl = clienti.find(c => c.id === i.clienteId);
      return !f || i.nome.toLowerCase().includes(f) || cl?.ragSoc.toLowerCase().includes(f);
    });
  }, [q, tab, clienti, impianti]);

  const popImp = selCliente && tab === 'clienti'
    ? impianti.filter(i => i.clienteId === selCliente.id)
    : null;

  return (
    <aside className="eb-side">
      <div className="eb-side__tabs">
        <button
          className={`eb-side__tab ${tab === 'clienti' ? 'is-active' : ''}`}
          onClick={() => { setTab('clienti'); setSelCliente(null); }}
        >
          <Icon name="users" size={12}/> Clienti
          <span className="eb-side__count">{clienti.length}</span>
        </button>
        <button
          className={`eb-side__tab ${tab === 'impianti' ? 'is-active' : ''}`}
          onClick={() => { setTab('impianti'); setSelCliente(null); }}
        >
          <Icon name="plant" size={12}/> Impianti
          <span className="eb-side__count">{impianti.length}</span>
        </button>
      </div>
      <div className="eb-side__search">
        <Icon name="search" size={12}/>
        <input
          placeholder={tab === 'clienti' ? 'cerca cliente…' : 'cerca impianto…'}
          value={q}
          onChange={(e) => setQ(e.target.value)}
        />
      </div>
      <div className="eb-side__list">
        {tab === 'clienti'
          ? matched.map(c => {
              const nImp = impianti.filter(i => i.clienteId === c.id).length;
              const active = selCliente?.id === c.id;
              const cLic = active ? window.EB_DATA.LICENZE_DI_CLIENTE(c.id) : [];
              return (
                <div key={c.id} className={`eb-side__group ${active ? 'is-open' : ''}`}>
                  <button
                    className={`eb-side__item ${active ? 'is-active' : ''}`}
                    onClick={() => setSelCliente(active ? null : c)}
                  >
                    <div className="eb-side__item-name">
                      <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{c.ragSoc}</span>
                      <span className="eb-side__item-arrow" style={{ transform: active ? 'rotate(90deg)' : 'rotate(0)' }}>
                        <Icon name="chev" size={10}/>
                      </span>
                    </div>
                    <div className="eb-side__item-meta">
                      <span>{c.citta}</span>
                      <span>·</span>
                      <span>{nImp} {nImp === 1 ? 'impianto' : 'impianti'}</span>
                    </div>
                  </button>
                  {active && (
                    <div className="eb-side__sublist">
                      <div className="eb-side__sublbl">◇ Licenze</div>
                      {cLic.map(l => {
                        const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza);
                        const lActive = selLicenza?.id === l.id;
                        return (
                          <button
                            key={l.id}
                            className={`eb-side__sub ${lActive ? 'is-active' : ''}`}
                            onClick={() => { setSelLicenza && setSelLicenza(l); setSelImpianto(null); }}
                          >
                            <div className="eb-side__sub-name">
                              <span>{l.id}</span>
                              <Dot status={l.pagato ? 'ok' : 'err'} size={7}/>
                            </div>
                            <div className="eb-side__sub-meta">
                              <span>{l.tipo} · {l.impianti.length} imp</span>
                              <span style={{ color: g < 90 ? 'var(--warn)' : 'var(--fg-3)' }}>+{g}g</span>
                            </div>
                          </button>
                        );
                      })}
                      {cLic.length === 0 && <div className="eb-side__sub-empty">Nessuna licenza</div>}
                    </div>
                  )}
                </div>
              );
            })
          : matched.map(i => {
              const cl = clienti.find(c => c.id === i.clienteId);
              const active = selImpianto?.id === i.id;
              return (
                <button
                  key={i.id}
                  className={`eb-side__item ${active ? 'is-active' : ''}`}
                  onClick={() => { setSelImpianto(i); setSelLicenza && setSelLicenza(null); }}
                >
                  <div className="eb-side__item-name">
                    <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{i.nome}</span>
                    <Dot status={i.online ? 'ok' : 'err'} size={8}/>
                  </div>
                  <div className="eb-side__item-meta">
                    <span>{cl?.ragSoc}</span>
                  </div>
                </button>
              );
            })
        }
      </div>
    </aside>
  );
}

function ContractFocus({ contratto, impianto, cliente, onMail, onHist }) {
  const giorniAllaScad = dUm(() => {
    const d = new Date(contratto.dataScadenza);
    const now = new Date('2026-04-29');
    return Math.round((d - now) / 86400000);
  }, [contratto]);

  const cells = [
    { lbl: 'Stato pagamento', val: <><Dot status={contratto.pagato ? 'ok' : 'err'} size={9}/> {contratto.pagato ? 'PAGATO' : 'NON SALDATO'}</> },
    { lbl: 'Importo contratto', val: `€ ${contratto.prezzo.toLocaleString('it-IT')}` },
    { lbl: 'Data attivazione', val: contratto.dataAttivazione },
    { lbl: 'Data scadenza', val: <>{contratto.dataScadenza} <small style={{ color: giorniAllaScad < 60 ? 'var(--warn)' : 'var(--fg-3)', fontWeight: 400, fontSize: 10, marginLeft: 6 }}>+{giorniAllaScad}g</small></> },
  ];

  // chart bars: pagamenti negli anni (mock)
  const bars = [3, 5, 7, 4, 8, 6, 9, 5, 7, 8, 11, 6];

  return (
    <div className="eb-focus">
      <div className="eb-focus__hd">
        <div>
          <h2>
            Contratto {contratto.tipo}
            <Tag kind={contratto.stato === 'attivo' ? 'ok' : contratto.stato === 'in scadenza' ? 'warn' : 'err'}>
              {contratto.stato}
            </Tag>
          </h2>
          <div className="eb-focus__id">
            ID {impianto.id.toUpperCase()}-{contratto.id.toUpperCase()} · {cliente.ragSoc} · {impianto.nome}
          </div>
        </div>
        <div style={{ display: 'flex', gap: 8 }}>
          <Btn kind="ghost" icon={<Icon name="download" size={12}/>}>Scarica PDF</Btn>
          <Btn kind="ghost" icon={<Icon name="file" size={12}/>}>Visualizza</Btn>
        </div>
      </div>

      <div className="eb-focus__grid">
        {cells.map(c => (
          <div className="eb-focus__cell" key={c.lbl}>
            <div className="eb-focus__cell-lbl">{c.lbl}</div>
            <div className="eb-focus__cell-val">{c.val}</div>
          </div>
        ))}
      </div>

      <div className="eb-focus__actions">
        <Btn kind={contratto.pagato ? 'ghost' : 'primary'} icon={<Icon name="mail" size={12}/>} onClick={onMail}>
          Invia sollecito
        </Btn>
        <div className="eb-focus__solleciti">
          <span>Solleciti inviati:</span>
          <b>{contratto.solleciti}</b>
          <Dot status={contratto.solleciti > 0 ? 'warn' : 'mute'} size={9} onClick={onHist} title="Storico solleciti"/>
          <Btn kind="ghost" onClick={onHist}>Storico</Btn>
        </div>
      </div>

      <div className="eb-focus__chart">
        <div className="eb-focus__chart-hd">
          <span>Storico pagamenti · ultimi 12 mesi</span>
          <span>€ tot {(bars.reduce((a,b) => a+b, 0) * 400).toLocaleString('it-IT')}</span>
        </div>
        <div className="eb-bars">
          {bars.map((v, i) => (
            <div key={i} className={`eb-bar ${i === 7 ? 'is-warn' : ''}`} style={{ height: `${v * 7}%` }} />
          ))}
        </div>
        <div style={{ display: 'flex', justifyContent: 'space-between', fontFamily: 'var(--mono)', fontSize: 9, color: 'var(--fg-3)', letterSpacing: '.06em', textTransform: 'uppercase' }}>
          <span>MAG '25</span><span>APR '26</span>
        </div>
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 16 }}>
        <div style={{ border: '1px solid var(--line)', padding: '14px 16px' }}>
          <div className="eb-card__hd"><span>Riferimento amministrativo</span></div>
          <div style={{ fontFamily: 'var(--mono)', fontSize: 12, lineHeight: 1.7 }}>
            <div>Codice cliente · <b>{cliente.id.toUpperCase()}</b></div>
            <div>P. IVA · <b>{cliente.piva}</b></div>
            <div>Riferente · <b>{cliente.referente}</b></div>
            <div>Email · <b>{cliente.email}</b></div>
          </div>
        </div>
        <div style={{ border: '1px solid var(--line)', padding: '14px 16px' }}>
          <div className="eb-card__hd"><span>Termini contrattuali</span></div>
          <div style={{ fontFamily: 'var(--mono)', fontSize: 12, lineHeight: 1.7 }}>
            <div>Pagamento · <b>30gg DF FM</b></div>
            <div>Modalità · <b>Bonifico SEPA</b></div>
            <div>IBAN · <b>IT60 X054 2811 1010 0000 0123 456</b></div>
            <div>Rinnovo · <b>tacito 12 mesi</b></div>
          </div>
        </div>
      </div>
    </div>
  );
}

function ClientHeaderCell({ cliente, onAnag }) {
  return (
    <div className="eb-db-top__cell">
      <div className="eb-db-top__lbl">Cliente</div>
      <button className="eb-db-top__name" onClick={onAnag} style={{ border: 'none', background: 'transparent', padding: 0, cursor: 'default', textAlign: 'left' }}>
        <span>{cliente.ragSoc}</span>
        <Icon name="chev" size={12}/>
      </button>
      <div className="eb-db-top__name-meta">
        <span>{cliente.citta}</span>
        <span>·</span>
        <span>{cliente.referente}</span>
        <span>·</span>
        <span>P.IVA {cliente.piva}</span>
      </div>
    </div>
  );
}

function ContractsBar({ contratti, sel, onSel }) {
  return (
    <div className="eb-db-top__cell" style={{ padding: 0 }}>
      <div className="eb-contracts">
        {contratti.map(c => (
          <button
            key={c.id}
            className={`eb-contract ${sel?.id === c.id ? 'is-active' : ''}`}
            onClick={() => onSel(c)}
          >
            <div className="eb-contract-lbl">Contratto</div>
            <div className="eb-contract-name">
              {c.tipo}
              <Dot status={c.pagato ? 'ok' : 'err'} size={7}/>
            </div>
            <div className="eb-contract-meta">
              {c.pagato ? 'pagato' : 'non saldato'} · scad {c.dataScadenza.slice(2).replace(/-/g, '/')}
            </div>
          </button>
        ))}
      </div>
    </div>
  );
}

function HeartbeatCell({ impianto }) {
  const [pulse, setPulse] = dUs(impianto.heartbeatSec || 0);
  dUe(() => {
    if (!impianto.online) return;
    const id = setInterval(() => setPulse(p => p + 1), 1000);
    return () => clearInterval(id);
  }, [impianto.online]);
  return (
    <div className="eb-heartbeat">
      <div className="eb-heartbeat__top">
        <span className="eb-heartbeat__lbl" style={{ color: impianto.online ? '#047857' : 'var(--err)' }}>
          {impianto.online ? 'CONNESSO' : 'OFFLINE'}
        </span>
        <span className={`eb-heartbeat__pulse ${impianto.online ? '' : 'eb-heartbeat__pulse--off'}`}/>
      </div>
      <div className="eb-heartbeat__sub">
        {impianto.online ? `heartbeat ogni 5s · last ${pulse}s ago` : 'no heartbeat da 4h 12m'}
      </div>
      <div className="eb-heartbeat__sub" style={{ fontSize: 9 }}>
        {impianto.ipAddress} · TLS · API v3
      </div>
    </div>
  );
}

function LeftColumn({ impianto, kpis, onPlcHist, onEbHist, onAssHist, onBackupHist, onFilesOpen, onLicHist }) {
  const ass = window.EB_DATA.STORICO_ASSISTENZE(impianto.id);
  const oreTot = ass.reduce((a, b) => a + b.ore, 0);
  const has = (id) => kpis.includes(id);
  const lic = window.EB_DATA.LICENZE_DI_IMPIANTO(impianto.id);
  return (
    <div className="eb-db-col">
      {has('plc') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>Versione PLC</span>
          <span>{impianto.plcTipo.split(' ')[0]}</span>
        </div>
        <div className="eb-card__title">
          <strong style={{ fontFamily: 'var(--mono)', fontSize: 16 }}>{impianto.plcVer}</strong>
          <Dot status="ok" size={9} onClick={onPlcHist} title="Storico versioni PLC"/>
        </div>
        <div style={{ fontFamily: 'var(--mono)', fontSize: 10, color: 'var(--fg-3)', letterSpacing: '.04em' }}>
          {impianto.plcTipo} · upd {window.EB_DATA.STORICO_VERSIONI(impianto.id, 'plc')[0].data}
        </div>
      </div>
      )}

      {has('eb') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>Versione EBATCH</span>
          <span>runtime</span>
        </div>
        <div className="eb-card__title">
          <strong style={{ fontFamily: 'var(--mono)', fontSize: 16 }}>{impianto.ebatchVer}</strong>
          <Dot status="ok" size={9} onClick={onEbHist} title="Storico versioni EBATCH"/>
        </div>
        <div style={{ fontFamily: 'var(--mono)', fontSize: 10, color: 'var(--fg-3)', letterSpacing: '.04em' }}>
          last upd {window.EB_DATA.STORICO_VERSIONI(impianto.id, 'eb')[0].data}
        </div>
      </div>
      )}

      {has('ass') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>Ore assistenza</span>
          <span>year-to-date</span>
        </div>
        <div className="eb-card__title">
          <div className="eb-card__big">
            {oreTot}<small>h</small>
          </div>
          <Dot status="ok" size={9} onClick={onAssHist} title="Storico assistenze"/>
        </div>
        <div className="eb-card__row">
          <span className="eb-card__row-l">Interventi</span>
          <span className="eb-card__row-r"><b>{ass.length}</b></span>
        </div>
        <div className="eb-card__row">
          <span className="eb-card__row-l">On-site</span>
          <span className="eb-card__row-r"><b>{ass.filter(a => a.tipo === 'On-site').length}</b></span>
        </div>
        <div className="eb-card__row">
          <span className="eb-card__row-l">Remoti</span>
          <span className="eb-card__row-r"><b>{ass.filter(a => a.tipo !== 'On-site').length}</b></span>
        </div>
      </div>
      )}

      {has('licenze') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>Licenze attive</span>
          <span className="eb-mono">{lic.length}</span>
        </div>
        {lic.length === 0 ? (
          <div style={{ fontSize: 11, color: 'var(--fg-3)' }}>Nessuna licenza assegnata</div>
        ) : lic.slice(0,2).map(l => {
          const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza);
          return (
            <div key={l.id} style={{
              padding: '8px 0', borderTop: '1px solid var(--line)',
              fontSize: 11.5, lineHeight: 1.5,
            }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', fontWeight: 600 }}>
                <span>{l.id} · {l.tipo}</span>
                <Tag kind={l.stato === 'attiva' ? 'ok' : 'warn'}>{l.stato}</Tag>
              </div>
              <div style={{ color: 'var(--fg-3)', fontSize: 10.5 }}>
                {l.copertura} · scad {l.dataScadenza} · {g}g
              </div>
            </div>
          );
        })}
        {onLicHist && lic.length > 0 && (
          <Btn kind="ghost" full style={{ marginTop: 8 }} onClick={onLicHist}>Tutte le licenze cliente</Btn>
        )}
      </div>
      )}

      {has('idImp') && (
      <div className="eb-card" style={{ marginTop: 'auto' }}>
        <div className="eb-card__hd">
          <span>Identificativo impianto</span>
        </div>
        <div style={{ fontFamily: 'var(--mono)', fontSize: 11, lineHeight: 1.7 }}>
          <div>ID · <b>{impianto.id.toUpperCase()}</b></div>
          <div>IP · <b>{impianto.ipAddress}</b></div>
          <div>Inst. · <b>{impianto.installato}</b></div>
        </div>
      </div>
      )}
    </div>
  );
}

function RightColumn({ impianto, kpis, onBackupHist, onFilesOpen }) {
  const has = (id) => kpis.includes(id);
  return (
    <div className="eb-db-col">
      {has('backup') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>Ultimo backup</span>
          <span className="eb-mono">automatico</span>
        </div>
        <div className="eb-card__big" style={{ fontSize: 18 }}>
          {impianto.ultimoBackup}
        </div>
        <div className="eb-card__row" style={{ marginTop: 8 }}>
          <span className="eb-card__row-l">Esito</span>
          <span className="eb-card__row-r">
            <Tag kind={impianto.backupOk ? 'ok' : 'err'}>{impianto.backupOk ? 'OK' : 'ERRORE'}</Tag>
            <Dot status={impianto.backupOk ? 'ok' : 'err'} size={9} onClick={onBackupHist} title="Storico backup"/>
          </span>
        </div>
        <div className="eb-card__row">
          <span className="eb-card__row-l">Prossimo</span>
          <span className="eb-card__row-r"><b>2026-04-30 03:00</b></span>
        </div>
        <div style={{ display: 'flex', gap: 6, marginTop: 10 }}>
          <Btn kind="ghost" full onClick={onBackupHist} icon={<Icon name="history" size={12}/>}>Storico</Btn>
        </div>
      </div>
      )}

      {has('files') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>File & allegati</span>
          <span className="eb-mono">{window.EB_DATA.FILES_ALLEGATI(impianto.id).length} doc</span>
        </div>
        <div style={{ display: 'flex', flexDirection: 'column', gap: 4, marginBottom: 10 }}>
          {window.EB_DATA.FILES_ALLEGATI(impianto.id).slice(0, 3).map((f, i) => (
            <div key={i} style={{ display: 'flex', alignItems: 'center', gap: 8, fontSize: 11 }}>
              <span style={{
                width: 22, height: 22, border: '1px solid var(--line-2)',
                display: 'inline-flex', alignItems: 'center', justifyContent: 'center',
                fontFamily: 'var(--mono)', fontSize: 8, letterSpacing: '.04em', textTransform: 'uppercase',
              }}>{f.tipo}</span>
              <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap', flex: 1 }}>{f.nome}</span>
            </div>
          ))}
        </div>
        <Btn kind="primary" full onClick={onFilesOpen} icon={<Icon name="upload" size={12}/>}>Apri archivio</Btn>
      </div>
      )}

      {has('api') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>API endpoint</span>
          <span className="eb-mono">v3.4</span>
        </div>
        <div style={{ fontFamily: 'var(--mono)', fontSize: 10, color: 'var(--fg-2)', lineHeight: 1.7 }}>
          <div style={{ color: 'var(--fg-3)' }}>POST</div>
          <div>/api/v3/plants/{impianto.id}/exec</div>
          <div style={{ color: 'var(--fg-3)', marginTop: 6 }}>GET</div>
          <div>/api/v3/plants/{impianto.id}/status</div>
        </div>
        <Btn kind="ghost" full style={{ marginTop: 10 }} icon={<Icon name="download" size={12}/>}>API key</Btn>
      </div>
      )}

      {has('alarms') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>Allarmi 24h</span>
          <span className="eb-mono">SCADA</span>
        </div>
        <div className="eb-card__title">
          <div className="eb-card__big" style={{ color: impianto.online ? 'var(--fg)' : 'var(--err)' }}>
            {impianto.online ? '3' : '17'}
          </div>
          <Tag kind={impianto.online ? 'mute' : 'err'}>{impianto.online ? 'low' : 'critical'}</Tag>
        </div>
        <div className="eb-card__row">
          <span className="eb-card__row-l">Critici</span>
          <span className="eb-card__row-r"><b>{impianto.online ? '0' : '4'}</b></span>
        </div>
        <div className="eb-card__row">
          <span className="eb-card__row-l">Warning</span>
          <span className="eb-card__row-r"><b>{impianto.online ? '3' : '13'}</b></span>
        </div>
      </div>
      )}

      {has('uptime') && (
      <div className="eb-card">
        <div className="eb-card__hd">
          <span>Uptime mensile</span>
          <span className="eb-mono">aprile '26</span>
        </div>
        <div className="eb-card__big">
          {impianto.online ? '99.7' : '94.2'}<small>%</small>
        </div>
        <div className="eb-bars" style={{ marginTop: 8, height: 30 }}>
          {[97,98,99,99,98,99,99,100,99,98,99,99,98,97].map((v,i) => (
            <div key={i} className="eb-bar" style={{ height: `${(v-90)*10}%` }}/>
          ))}
        </div>
      </div>
      )}
    </div>
  );
}

function LicenseDashboard({ licenza, cliente, impianti, onPickImpianto, onAnag, onBack }) {
  const g = window.EB_DATA.GIORNI_A_SCADENZA(licenza.dataScadenza);
  const impCovered = impianti.filter(i => licenza.impianti.includes(i.id));
  const onlineCount = impCovered.filter(i => i.online).length;
  const stato = licenza.stato === 'attiva' ? 'ok' : 'warn';

  return (
    <div className="eb-canvas__license">
      {/* HEADER LICENZA */}
      <div className="eb-lic-hd">
        <div className="eb-lic-hd__main">
          <div className="eb-lic-hd__crumb">
            <button onClick={onBack} className="eb-lic-hd__back">
              <Icon name="chev" size={11}/> torna ai clienti
            </button>
            <span style={{ color: 'var(--fg-3)' }}>›</span>
            <button onClick={onAnag} className="eb-lic-hd__back">
              {cliente.ragSoc}
            </button>
            <span style={{ color: 'var(--fg-3)' }}>›</span>
            <span style={{ fontFamily: 'var(--mono)', color: 'var(--fg-2)' }}>{licenza.id}</span>
          </div>
          <h1 className="eb-lic-hd__title">
            {licenza.tipo}
            <Tag kind={stato}>{licenza.stato}</Tag>
            <Tag kind={licenza.pagato ? 'ok' : 'err'}>{licenza.pagato ? 'pagato' : 'non saldato'}</Tag>
          </h1>
          <div className="eb-lic-hd__sub">
            {licenza.copertura} · {impCovered.length} {impCovered.length === 1 ? 'impianto' : 'impianti'} coperti · attivata {licenza.dataAttivazione}
          </div>
        </div>
        <div className="eb-lic-hd__side">
          <div className="eb-lic-hd__cell">
            <div className="eb-lic-hd__cell-lbl">Importo</div>
            <div className="eb-lic-hd__cell-val">€ {licenza.prezzo.toLocaleString('it-IT')}</div>
          </div>
          <div className="eb-lic-hd__cell">
            <div className="eb-lic-hd__cell-lbl">Scadenza</div>
            <div className="eb-lic-hd__cell-val">{licenza.dataScadenza}</div>
            <div className="eb-lic-hd__cell-meta" style={{ color: g < 90 ? 'var(--warn)' : 'var(--fg-3)' }}>+{g} giorni</div>
          </div>
          <div className="eb-lic-hd__cell">
            <div className="eb-lic-hd__cell-lbl">Seats</div>
            <div className="eb-lic-hd__cell-val">{licenza.seats}</div>
          </div>
        </div>
      </div>

      {/* MODULI */}
      <div className="eb-lic-modules">
        <div className="eb-lic-modules__lbl">Moduli inclusi</div>
        <div className="eb-lic-modules__list">
          {licenza.moduli.map(m => (
            <span key={m} className="eb-pill eb-pill--ok">{m}</span>
          ))}
        </div>
      </div>

      {/* IMPIANTI COPERTI */}
      <div className="eb-lic-imp__hd">
        <h2>Impianti coperti da questa licenza</h2>
        <div className="eb-lic-imp__stats">
          <span><b style={{ color: 'var(--ok)' }}>{onlineCount}</b> online</span>
          <span>·</span>
          <span><b>{impCovered.length - onlineCount}</b> offline</span>
          <span>·</span>
          <span>{impCovered.length} totali</span>
        </div>
      </div>

      <div className="eb-lic-imp__grid">
        {impCovered.map(i => (
          <button key={i.id} className="eb-lic-imp__card" onClick={() => onPickImpianto(i)}>
            <div className="eb-lic-imp__card-top">
              <div>
                <div className="eb-lic-imp__card-name">{i.nome}</div>
                <div className="eb-lic-imp__card-id">{i.id.toUpperCase()} · {i.plcTipo}</div>
              </div>
              <Dot status={i.online ? 'ok' : 'err'} size={10}/>
            </div>
            <div className="eb-lic-imp__card-meta">
              <div><span>IP</span><b>{i.ipAddress}</b></div>
              <div><span>EBATCH</span><b>{i.ebatchVer}</b></div>
              <div><span>Backup</span><b>{i.ultimoBackup.split(' ')[0]}</b></div>
              <div><span>Stato</span><Tag kind={i.online ? 'ok' : 'err'}>{i.online ? 'connesso' : 'offline'}</Tag></div>
            </div>
            <div className="eb-lic-imp__card-foot">
              <span>Apri dashboard impianto</span>
              <Icon name="arrow" size={11}/>
            </div>
          </button>
        ))}
      </div>
    </div>
  );
}

function Dashboard({ clienti, impianti, kpis, selImpianto, setSelImpianto, selLicenza, setSelLicenza, ...sideProps }) {
  const cliente = selImpianto ? clienti.find(c => c.id === selImpianto.clienteId) : null;
  const contratti = selImpianto ? window.EB_DATA.CONTRATTI(selImpianto.id) : [];
  const [selContr, setSelContr] = dUs(null);
  const _kpis = kpis || ['plc','eb','ass','backup','files','api'];

  // overlays
  const [showAnag, setShowAnag] = dUs(false);
  const [showPlc, setShowPlc] = dUs(false);
  const [showEb, setShowEb] = dUs(false);
  const [showBackup, setShowBackup] = dUs(false);
  const [showAss, setShowAss] = dUs(false);
  const [showSollHist, setShowSollHist] = dUs(false);
  const [showMail, setShowMail] = dUs(false);
  const [showFiles, setShowFiles] = dUs(false);

  dUe(() => {
    if (selImpianto) {
      const c = window.EB_DATA.CONTRATTI(selImpianto.id);
      const unpaid = c.find(x => !x.pagato) || c[0];
      setSelContr(unpaid);
    }
  }, [selImpianto?.id]);

  return (
    <>
      <Sidebar
        clienti={clienti}
        impianti={impianti}
        selImpianto={selImpianto}
        setSelImpianto={setSelImpianto}
        selLicenza={selLicenza}
        setSelLicenza={setSelLicenza}
        {...sideProps}
      />
      <section className="eb-canvas">
        {!selImpianto && !selLicenza ? (
          <div className="eb-canvas__empty">
            <div className="eb-canvas__empty-mark">▣</div>
            <p>Seleziona un cliente, una licenza o un impianto</p>
            <p style={{ fontSize: 11, color: 'var(--fg-3)', textTransform: 'none', letterSpacing: 0, fontFamily: 'var(--sans)' }}>
              {clienti.length} clienti · {window.EB_DATA.LICENZE.length} licenze · {impianti.length} impianti
            </p>
          </div>
        ) : selLicenza && !selImpianto ? (
          <LicenseDashboard
            licenza={selLicenza}
            cliente={clienti.find(c => c.id === selLicenza.clienteId)}
            impianti={impianti}
            onPickImpianto={(i) => setSelImpianto(i)}
            onAnag={() => setShowAnag(true)}
            onBack={() => { setSelLicenza(null); sideProps.setSelCliente && sideProps.setSelCliente(null); }}
          />
        ) : cliente && selContr ? (
          <>
            <div className="eb-db-top">
              <ClientHeaderCell cliente={cliente} onAnag={() => setShowAnag(true)}/>
              <ContractsBar contratti={contratti} sel={selContr} onSel={setSelContr}/>
              <HeartbeatCell impianto={selImpianto}/>
            </div>
            <div className="eb-db-body">
              <LeftColumn
                impianto={selImpianto}
                kpis={_kpis}
                onPlcHist={() => setShowPlc(true)}
                onEbHist={() => setShowEb(true)}
                onAssHist={() => setShowAss(true)}
                onBackupHist={() => setShowBackup(true)}
                onFilesOpen={() => setShowFiles(true)}
              />
              <ContractFocus
                contratto={selContr}
                impianto={selImpianto}
                cliente={cliente}
                onMail={() => setShowMail(true)}
                onHist={() => setShowSollHist(true)}
              />
              <RightColumn
                impianto={selImpianto}
                kpis={_kpis}
                onBackupHist={() => setShowBackup(true)}
                onFilesOpen={() => setShowFiles(true)}
              />
            </div>

            <AnagraficaOverlay open={showAnag} onClose={() => setShowAnag(false)} cliente={cliente}/>
            <VersioniOverlay open={showPlc} onClose={() => setShowPlc(false)} kind="plc" impianto={selImpianto}/>
            <VersioniOverlay open={showEb} onClose={() => setShowEb(false)} kind="eb" impianto={selImpianto}/>
            <BackupOverlay open={showBackup} onClose={() => setShowBackup(false)} impianto={selImpianto}/>
            <AssistenzeOverlay open={showAss} onClose={() => setShowAss(false)} impianto={selImpianto}/>
            <SollecitiStoricoOverlay open={showSollHist} onClose={() => setShowSollHist(false)} impianto={selImpianto} contratto={selContr}/>
            <MailSollecitoOverlay open={showMail} onClose={() => setShowMail(false)} impianto={selImpianto} cliente={cliente} contratto={selContr}
              onSent={() => { selContr.solleciti = (selContr.solleciti || 0) + 1; }}
            />
            <FilesOverlay open={showFiles} onClose={() => setShowFiles(false)} impianto={selImpianto} cliente={cliente}/>
          </>
        ) : null}
      </section>
    </>
  );
}

window.EB_DASHBOARD = { Dashboard };
