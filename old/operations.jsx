// operations.jsx — pagina filtri avanzati per operatori del sito
const { Btn, Field, Input, Icon, Tag, Dot, Overlay } = window.EB_UI;
const { MailSollecitoOverlay } = window.EB_OVERLAYS;
const { useState: oUs, useMemo: oUm } = React;

const PRESETS = [
  { id: 'all',         lbl: 'Tutte',                tone: '',    fn: () => true },
  { id: 'unpaid',      lbl: 'Non pagate',           tone: 'err', fn: (l) => !l.pagato },
  { id: 'expiring60',  lbl: 'In scadenza ≤ 60gg',   tone: 'warn', fn: (l) => { const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza); return g >= 0 && g <= 60; } },
  { id: 'expiring90',  lbl: 'In scadenza ≤ 90gg',   tone: 'warn', fn: (l) => { const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza); return g >= 0 && g <= 90; } },
  { id: 'expired',     lbl: 'Scadute',              tone: 'err', fn: (l) => window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza) < 0 },
  { id: 'active',      lbl: 'Attive',               tone: 'ok',  fn: (l) => l.stato === 'attiva' },
  { id: 'site',        lbl: 'Site License',         tone: '',    fn: (l) => /tutti/i.test(l.copertura) || l.tipo === 'Site License' },
  { id: 'multiplant',  lbl: 'Multi-impianto',       tone: '',    fn: (l) => l.impianti.length > 1 },
];

function OperationsPage({ onNavToImpianto }) {
  const [preset, setPreset] = oUs('expiring90');
  const [q, setQ] = oUs('');
  const [statoF, setStatoF] = oUs('any');
  const [pagatoF, setPagatoF] = oUs('any');
  const [tipoF, setTipoF] = oUs('any');
  const [scadEntro, setScadEntro] = oUs('');
  const [importoMin, setImportoMin] = oUs('');
  const [openId, setOpenId] = oUs(null);
  const [showMail, setShowMail] = oUs(null);

  const allLic = window.EB_DATA.LICENZE;

  const counts = oUm(() => {
    const o = {};
    PRESETS.forEach(p => { o[p.id] = allLic.filter(p.fn).length; });
    return o;
  }, [allLic]);

  const tipiUnici = oUm(() => [...new Set(allLic.map(l => l.tipo))], [allLic]);

  const filtered = oUm(() => {
    const presetFn = PRESETS.find(p => p.id === preset)?.fn || (() => true);
    return allLic.filter(l => {
      if (!presetFn(l)) return false;
      if (statoF !== 'any' && l.stato !== statoF) return false;
      if (pagatoF === 'paid' && !l.pagato) return false;
      if (pagatoF === 'unpaid' && l.pagato) return false;
      if (tipoF !== 'any' && l.tipo !== tipoF) return false;
      if (scadEntro) {
        const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza);
        const limite = window.EB_DATA.GIORNI_A_SCADENZA(scadEntro);
        if (g > limite) return false;
      }
      if (importoMin && l.prezzo < parseFloat(importoMin)) return false;
      if (q) {
        const cl = window.EB_DATA.CLIENTI.find(c => c.id === l.clienteId);
        const blob = `${l.id} ${l.tipo} ${l.copertura} ${cl?.ragSoc || ''} ${cl?.citta || ''}`.toLowerCase();
        if (!blob.includes(q.toLowerCase())) return false;
      }
      return true;
    }).sort((a, b) => {
      const ga = window.EB_DATA.GIORNI_A_SCADENZA(a.dataScadenza);
      const gb = window.EB_DATA.GIORNI_A_SCADENZA(b.dataScadenza);
      // unpaid first, then by closest expiry
      if (a.pagato !== b.pagato) return a.pagato ? 1 : -1;
      return ga - gb;
    });
  }, [preset, q, statoF, pagatoF, tipoF, scadEntro, importoMin, allLic]);

  // KPI strip riassuntiva
  const stats = oUm(() => {
    const totale = filtered.reduce((a, l) => a + l.prezzo, 0);
    const nonSaldate = filtered.filter(l => !l.pagato);
    const importoNonSaldato = nonSaldate.reduce((a, l) => a + l.prezzo, 0);
    const inScadenza60 = filtered.filter(l => {
      const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza);
      return g >= 0 && g <= 60;
    }).length;
    const scadute = filtered.filter(l => window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza) < 0).length;
    return [
      { lbl: 'Risultati', val: filtered.length, sub: `di ${allLic.length} totali` },
      { lbl: 'Importo totale', val: `€ ${(totale/1000).toFixed(0)}k`, sub: 'su risultati filtrati' },
      { lbl: 'Non saldato', val: `€ ${(importoNonSaldato/1000).toFixed(0)}k`, sub: `${nonSaldate.length} licenze` },
      { lbl: '⚠ Critiche', val: scadute + inScadenza60, sub: `${scadute} scadute · ${inScadenza60} <60gg` },
    ];
  }, [filtered, allLic]);

  const reset = () => {
    setPreset('all'); setQ(''); setStatoF('any'); setPagatoF('any');
    setTipoF('any'); setScadEntro(''); setImportoMin('');
  };

  return (
    <div className="eb-page">
      <div className="eb-page__inner">
        <div className="eb-page__hd">
          <div>
            <h1>Operations · Licenze</h1>
            <p>Vista operativa con filtri avanzati per gestione scadenze, solleciti e rinnovi.</p>
          </div>
          <div className="eb-page__actions">
            <Btn kind="ghost" icon={<Icon name="download" size={12}/>}>Esporta CSV</Btn>
            <Btn kind="primary" icon={<Icon name="mail" size={12}/>}>Solleciti batch</Btn>
          </div>
        </div>

        {/* KPI strip */}
        <div className="eb-stat-strip">
          {stats.map(s => (
            <div className="eb-stat-strip__cell" key={s.lbl}>
              <div className="eb-stat-strip__lbl">{s.lbl}</div>
              <div className="eb-stat-strip__val">
                {s.val}
              </div>
              <div style={{ fontSize: 10.5, color: 'var(--fg-3)', marginTop: 4, fontFamily: 'var(--mono)' }}>{s.sub}</div>
            </div>
          ))}
        </div>

        {/* Preset chips */}
        <div className="eb-ops__chips">
          {PRESETS.map(p => (
            <button
              key={p.id}
              className={`eb-ops__chip ${preset === p.id ? 'is-active' : ''} ${p.tone ? `eb-ops__chip--${p.tone}` : ''}`}
              onClick={() => setPreset(p.id)}
            >
              {p.lbl}
              <span className="eb-ops__chip-count">{counts[p.id]}</span>
            </button>
          ))}
        </div>

        {/* Filtri avanzati */}
        <div className="eb-ops__filters">
          <div className="eb-ops__field">
            <span className="eb-ops__field-lbl">Cerca</span>
            <input value={q} onChange={(e) => setQ(e.target.value)} placeholder="cliente, ID, tipo…"/>
          </div>
          <div className="eb-ops__field">
            <span className="eb-ops__field-lbl">Pagamento</span>
            <select value={pagatoF} onChange={(e) => setPagatoF(e.target.value)}>
              <option value="any">qualsiasi</option>
              <option value="paid">pagate</option>
              <option value="unpaid">non saldate</option>
            </select>
          </div>
          <div className="eb-ops__field">
            <span className="eb-ops__field-lbl">Stato</span>
            <select value={statoF} onChange={(e) => setStatoF(e.target.value)}>
              <option value="any">qualsiasi</option>
              <option value="attiva">attiva</option>
              <option value="in scadenza">in scadenza</option>
              <option value="scaduta">scaduta</option>
              <option value="sospesa">sospesa</option>
            </select>
          </div>
          <div className="eb-ops__field">
            <span className="eb-ops__field-lbl">Tipo licenza</span>
            <select value={tipoF} onChange={(e) => setTipoF(e.target.value)}>
              <option value="any">qualsiasi</option>
              {tipiUnici.map(t => <option key={t} value={t}>{t}</option>)}
            </select>
          </div>
          <div className="eb-ops__field">
            <span className="eb-ops__field-lbl">Scade entro</span>
            <input type="date" value={scadEntro} onChange={(e) => setScadEntro(e.target.value)}/>
          </div>
          <div className="eb-ops__field">
            <span className="eb-ops__field-lbl">Importo minimo €</span>
            <input type="number" value={importoMin} onChange={(e) => setImportoMin(e.target.value)} placeholder="es. 5000"/>
          </div>
          <div className="eb-ops__field">
            <span className="eb-ops__field-lbl">Risultati</span>
            <div style={{ padding: '8px 10px', fontFamily: 'var(--mono)', fontSize: 13, fontWeight: 600 }}>
              {filtered.length} licenze
            </div>
          </div>
          <button className="eb-ops__reset" onClick={reset}>Reset filtri</button>
        </div>

        {/* Risultati espandibili */}
        {filtered.length === 0 ? (
          <div className="eb-ops__empty">
            Nessuna licenza corrisponde ai criteri selezionati.<br/>
            <small style={{ marginTop: 8, display: 'inline-block' }}>Prova a rimuovere qualche filtro o cambiare il preset.</small>
          </div>
        ) : filtered.map(l => {
          const cl = window.EB_DATA.CLIENTI.find(c => c.id === l.clienteId);
          const g = window.EB_DATA.GIORNI_A_SCADENZA(l.dataScadenza);
          const isOpen = openId === l.id;
          const flagTone = !l.pagato ? 'err' : g < 0 ? 'err' : g <= 60 ? 'warn' : 'ok';
          const dueTone = g < 0 ? 'var(--err)' : g <= 60 ? 'var(--warn)' : g <= 180 ? 'var(--primary)' : 'var(--ok)';
          // 0..1 progress (max 365gg)
          const dueProg = Math.max(0, Math.min(1, g / 365));
          const impCovered = window.EB_DATA.IMPIANTI.filter(i => l.impianti.includes(i.id));
          return (
            <div key={l.id} className={`eb-ops__row ${isOpen ? 'is-open' : ''}`}>
              <button className="eb-ops__row-hd" onClick={() => setOpenId(isOpen ? null : l.id)}>
                <span className={`eb-ops__row-flag is-${flagTone}`}/>
                <div>
                  <span className="eb-ops__col-lbl">Licenza · {cl?.ragSoc}</span>
                  <div className="eb-ops__col-id">{l.id} <small>{l.tipo}</small></div>
                </div>
                <div className="eb-ops__col">
                  <span className="eb-ops__col-lbl">Copertura</span>
                  <b>{l.copertura}</b>
                  <div style={{ color: 'var(--fg-3)', fontSize: 11, marginTop: 2 }}>{l.impianti.length} impianti</div>
                </div>
                <div className="eb-ops__col">
                  <span className="eb-ops__col-lbl">Pagamento</span>
                  <Tag kind={l.pagato ? 'ok' : 'err'}>{l.pagato ? 'pagato' : 'non saldato'}</Tag>
                </div>
                <div className="eb-ops__col">
                  <span className="eb-ops__col-lbl">Importo</span>
                  <b className="eb-ops__col-mono">€ {l.prezzo.toLocaleString('it-IT')}</b>
                </div>
                <div className="eb-ops__col eb-ops__col-due">
                  <span className="eb-ops__col-lbl">Scadenza</span>
                  <b className="eb-ops__col-mono">{l.dataScadenza}</b>
                  <span style={{ fontSize: 10.5, color: dueTone, fontFamily: 'var(--mono)', fontWeight: 700 }}>
                    {g < 0 ? `scaduta da ${Math.abs(g)}gg` : `+${g}gg`}
                  </span>
                  <div className="eb-ops__col-due-bar">
                    <span style={{ width: `${dueProg * 100}%`, background: dueTone }}/>
                  </div>
                </div>
                <Tag kind={l.stato === 'attiva' ? 'ok' : l.stato === 'in scadenza' ? 'warn' : 'err'}>{l.stato}</Tag>
                <span className="eb-ops__chev"><Icon name="chev" size={14}/></span>
              </button>

              {isOpen && (
                <div className="eb-ops__row-body">
                  <div className="eb-ops__sec">
                    <h4>Dettagli licenza</h4>
                    <dl className="eb-ops__kv">
                      <dt>Cliente</dt><dd>{cl?.ragSoc} <small style={{ color: 'var(--fg-3)', fontFamily: 'var(--mono)', fontWeight: 500 }}>· {cl?.citta}</small></dd>
                      <dt>P.IVA</dt><dd className="eb-ops__col-mono">{cl?.piva}</dd>
                      <dt>Referente</dt><dd>{cl?.referente}</dd>
                      <dt>Email</dt><dd className="eb-ops__col-mono">{cl?.email}</dd>
                      <dt>Tipo</dt><dd>{l.tipo}</dd>
                      <dt>Moduli</dt><dd>{(l.moduli || []).join(' · ')}</dd>
                      <dt>Seats</dt><dd>{l.seats}</dd>
                      <dt>Attivata</dt><dd className="eb-ops__col-mono">{l.dataAttivazione}</dd>
                      <dt>Scade</dt><dd className="eb-ops__col-mono" style={{ color: dueTone }}>{l.dataScadenza} ({g < 0 ? `scaduta da ${Math.abs(g)}gg` : `+${g}gg`})</dd>
                    </dl>
                    <div className="eb-ops__actions">
                      <Btn kind={l.pagato ? 'ghost' : 'primary'} icon={<Icon name="mail" size={12}/>} onClick={() => setShowMail(l)}>
                        {l.pagato ? 'Email cliente' : 'Sollecito pagamento'}
                      </Btn>
                      <Btn kind="ghost" icon={<Icon name="download" size={12}/>}>Fattura PDF</Btn>
                      <Btn kind="ghost" icon={<Icon name="history" size={12}/>}>Storico</Btn>
                      <Btn kind="ghost" icon={<Icon name="arrow" size={12}/>}>Rinnova</Btn>
                    </div>
                  </div>
                  <div className="eb-ops__sec">
                    <h4>Impianti coperti ({impCovered.length})</h4>
                    <div className="eb-ops__imp-list">
                      {impCovered.map(i => (
                        <div key={i.id} className="eb-ops__imp">
                          <Dot status={i.online ? 'ok' : 'err'} size={9}/>
                          <b>{i.nome}</b>
                          <small>{i.id.toUpperCase()}</small>
                          <small>{i.plcTipo}</small>
                          <small style={{ fontFamily: 'var(--mono)' }}>{i.ipAddress}</small>
                          <Btn kind="ghost" icon={<Icon name="arrow" size={11}/>} onClick={() => onNavToImpianto && onNavToImpianto(i)}>
                            Apri dashboard
                          </Btn>
                        </div>
                      ))}
                      {impCovered.length === 0 && <div style={{ color: 'var(--fg-3)', fontSize: 11.5, padding: 8 }}>Nessun impianto associato</div>}
                    </div>
                  </div>
                </div>
              )}
            </div>
          );
        })}

        {/* Sollecito pagamento — riusa overlay full-screen della dashboard */}
        {showMail && (() => {
          const cl = window.EB_DATA.CLIENTI.find(c => c.id === showMail.clienteId);
          const impL = window.EB_DATA.IMPIANTI.filter(i => showMail.impianti.includes(i.id));
          // contratto-shape adapter: la licenza ha già tutti i campi necessari
          // (tipo, prezzo, pagato, dataAttivazione, dataScadenza, solleciti)
          const contrattoShape = {
            ...showMail,
            // copertura potrebbe essere più descrittiva del singolo impianto
            tipo: `${showMail.tipo} (${showMail.id})`,
            solleciti: showMail.solleciti || 0,
          };
          // se la licenza copre più impianti, usa il primo come riferimento doc
          const impRef = impL[0] || { id: '—', nome: showMail.copertura };
          return (
            <MailSollecitoOverlay
              open
              onClose={() => setShowMail(null)}
              impianto={impRef}
              cliente={cl}
              contratto={contrattoShape}
              onSent={() => { showMail.solleciti = (showMail.solleciti || 0) + 1; }}
            />
          );
        })()}

      </div>
    </div>
  );
}

window.EB_OPS = { OperationsPage };
