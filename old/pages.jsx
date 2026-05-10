// pages.jsx — Utenti & Permessi, Log

const { Btn, Icon, Tag, Dot, Overlay, Field, Input } = window.EB_UI;
const { useState: pUs, useMemo: pUm } = React;

function UtentiPage() {
  const [users, setUsers] = pUs(window.EB_DATA.UTENTI_SISTEMA);
  const [showInv, setShowInv] = pUs(false);
  const [showPerm, setShowPerm] = pUs(false);
  const [filter, setFilter] = pUs('tutti');
  const [q, setQ] = pUs('');

  const filtered = users.filter(u => {
    if (filter !== 'tutti' && u.stato !== filter) return false;
    if (q && !(u.nome.toLowerCase().includes(q.toLowerCase()) || u.email.toLowerCase().includes(q.toLowerCase()))) return false;
    return true;
  });

  const stats = [
    { lbl: 'Totale utenti', val: users.length },
    { lbl: 'Attivi', val: users.filter(u => u.stato === 'attivo').length },
    { lbl: 'Sospesi', val: users.filter(u => u.stato === 'sospeso').length, kind: 'warn' },
    { lbl: 'Inviti pendenti', val: users.filter(u => u.stato === 'invitato').length, kind: 'mute' },
  ];

  return (
    <div className="eb-page">
      <div className="eb-page__inner">
      <div className="eb-page__hd">
        <div>
          <h1>Utenti & Permessi</h1>
          <p>Gestione accessi alla console EBATCH e ai relativi permessi per area.</p>
        </div>
        <div className="eb-page__actions">
          <Btn kind="ghost" icon={<Icon name="lock" size={12}/>} onClick={() => setShowPerm(true)}>Matrice permessi</Btn>
          <Btn kind="primary" icon={<Icon name="plus" size={12}/>} onClick={() => setShowInv(true)}>Invita utente</Btn>
        </div>
      </div>

      <div className="eb-stat-strip">
        {stats.map(s => (
          <div className="eb-stat-strip__cell" key={s.lbl}>
            <div className="eb-stat-strip__lbl">{s.lbl}</div>
            <div className="eb-stat-strip__val">{s.val}</div>
          </div>
        ))}
      </div>

      <div className="eb-filters">
        <div className="eb-filters__group">
          {['tutti', 'attivo', 'sospeso', 'invitato'].map(f => (
            <button key={f} className={`eb-filters__btn ${filter === f ? 'is-active' : ''}`} onClick={() => setFilter(f)}>
              {f}
            </button>
          ))}
        </div>
        <Input placeholder="cerca per nome o email…" value={q} onChange={(e) => setQ(e.target.value)} style={{ width: 260 }}/>
      </div>

      <div className="eb-tbl-wrap">
        <table className="eb-tbl">
          <thead><tr><th>Utente</th><th>Email</th><th>Ruolo</th><th>Stato</th><th>Ultimo accesso</th><th></th></tr></thead>
          <tbody>
            {filtered.map(u => (
              <tr key={u.id}>
                <td>
                  <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
                    <span style={{ width: 26, height: 26, border: '1px solid var(--line)', display: 'inline-flex', alignItems: 'center', justifyContent: 'center', fontFamily: 'var(--mono)', fontSize: 10, fontWeight: 700, background: u.ruolo === 'Cliente' ? 'var(--primary-soft)' : 'transparent', color: u.ruolo === 'Cliente' ? 'var(--primary)' : 'inherit' }}>
                      {u.nome.split(' ').map(p => p[0]).slice(0,2).join('')}
                    </span>
                    <div>
                      <b>{u.nome}</b>
                      {u.clienteId && <div style={{ fontSize: 10, color: 'var(--fg-3)', fontFamily: 'var(--mono)' }}>cliente {u.clienteId}</div>}
                    </div>
                  </div>
                </td>
                <td>{u.email}</td>
                <td><span className={`eb-pill ${u.ruolo === 'Cliente' ? 'eb-pill--ok' : ''}`}>{u.ruolo}</span></td>
                <td>
                  <span className={`eb-pill eb-pill--${u.stato === 'attivo' ? 'ok' : u.stato === 'sospeso' ? 'warn' : 'mute'}`}>
                    {u.stato}
                  </span>
                </td>
                <td>{u.ultimoAccesso}</td>
                <td>
                  <div style={{ display: 'flex', gap: 6 }}>
                    <Btn kind="ghost">Modifica</Btn>
                    <Btn kind="ghost">{u.stato === 'sospeso' ? 'Riattiva' : 'Sospendi'}</Btn>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <Overlay open={showInv} onClose={() => setShowInv(false)} size="sm" title="Invita nuovo utente">
        <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
          <Field label="Email aziendale"><Input placeholder="nome.cognome@elettrondata.it"/></Field>
          <Field label="Ruolo">
            <select className="eb-input"><option>Tecnico</option><option>Amministrazione</option><option>Commerciale</option><option>Viewer</option><option>Admin</option><option>Cliente</option></select>
          </Field>
          <Field label="Cliente associato (solo per ruolo Cliente)" hint="Se ruolo = Cliente, l'utente vedrà solo gli impianti di questa azienda">
            <select className="eb-input">
              <option value="">— nessuno —</option>
              {window.EB_DATA.CLIENTI.map(c => <option key={c.id} value={c.id}>{c.ragSoc}</option>)}
            </select>
          </Field>
          <Field label="Messaggio (opzionale)"><Input placeholder="Benvenuto in EBATCH Console…"/></Field>
          <div style={{ display: 'flex', gap: 8, justifyContent: 'flex-end', marginTop: 8 }}>
            <Btn kind="ghost" onClick={() => setShowInv(false)}>Annulla</Btn>
            <Btn kind="primary" icon={<Icon name="send" size={12}/>} onClick={() => setShowInv(false)}>Invia invito</Btn>
          </div>
        </div>
      </Overlay>

      </div>
      <Overlay open={showPerm} onClose={() => setShowPerm(false)} size="lg" title="Matrice permessi · per ruolo"
        subtitle="RW = lettura/scrittura · R = sola lettura · — = nessun accesso">
        <table className="eb-tbl">
          <thead><tr><th>Area</th><th>Admin</th><th>Tecnico</th><th>Amministrazione</th><th>Commerciale</th><th>Viewer</th><th style={{ background: 'var(--primary-soft)', color: 'var(--primary)' }}>Cliente</th></tr></thead>
          <tbody>
            {window.EB_DATA.PERMESSI_MATRIX.map(r => (
              <tr key={r.area}>
                <td><b>{r.area}</b></td>
                {['admin','tecnico','amministrazione','commerciale','viewer','cliente'].map(k => (
                  <td key={k}>
                    <span className={`eb-pill ${r[k] === 'RW' ? 'eb-pill--ok' : r[k] === 'R' ? '' : 'eb-pill--mute'}`}>{r[k]}</span>
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </Overlay>
    </div>
  );
}

function LogPage() {
  const [src, setSrc] = pUs('sito');
  const [lvl, setLvl] = pUs('all');
  const [q, setQ] = pUs('');

  const data = src === 'sito' ? window.EB_DATA.LOG_SITO : window.EB_DATA.LOG_EBATCH;
  const filtered = data.filter(l => {
    if (lvl !== 'all' && l.livello !== lvl) return false;
    if (q) {
      const blob = JSON.stringify(l).toLowerCase();
      if (!blob.includes(q.toLowerCase())) return false;
    }
    return true;
  });

  const stats = [
    { lbl: 'Totale eventi', val: data.length },
    { lbl: 'Info',  val: data.filter(d => d.livello === 'info').length },
    { lbl: 'Warn',  val: data.filter(d => d.livello === 'warn').length },
    { lbl: 'Error', val: data.filter(d => d.livello === 'error').length },
  ];

  return (
    <div className="eb-page">
      <div className="eb-page__inner">
      <div className="eb-page__hd">
        <div>
          <h1>Log di sistema</h1>
          <p>Eventi dell'applicazione web e telemetria operativa dei nodi EBATCH connessi.</p>
        </div>
        <div className="eb-page__actions">
          <Btn kind="ghost" icon={<Icon name="download" size={12}/>}>Esporta CSV</Btn>
          <Btn kind="ghost" icon={<Icon name="download" size={12}/>}>JSON</Btn>
        </div>
      </div>

      <div className="eb-stat-strip">
        {stats.map(s => (
          <div className="eb-stat-strip__cell" key={s.lbl}>
            <div className="eb-stat-strip__lbl">{s.lbl}</div>
            <div className="eb-stat-strip__val">{s.val.toLocaleString('it-IT')}</div>
          </div>
        ))}
      </div>

      <div className="eb-filters">
        <div className="eb-filters__group">
          <button className={`eb-filters__btn ${src === 'sito' ? 'is-active' : ''}`} onClick={() => setSrc('sito')}>Log sito</button>
          <button className={`eb-filters__btn ${src === 'ebatch' ? 'is-active' : ''}`} onClick={() => setSrc('ebatch')}>Log EBATCH</button>
        </div>
        <div className="eb-filters__group">
          {['all', 'info', 'warn', 'error'].map(l => (
            <button key={l} className={`eb-filters__btn ${lvl === l ? 'is-active' : ''}`} onClick={() => setLvl(l)}>{l}</button>
          ))}
        </div>
        <Input placeholder="cerca…" value={q} onChange={(e) => setQ(e.target.value)} style={{ width: 240 }}/>
        <span style={{ marginLeft: 'auto', fontFamily: 'var(--mono)', fontSize: 11, color: 'var(--fg-3)', letterSpacing: '.04em' }}>
          {filtered.length} / {data.length} eventi
        </span>
      </div>

      <div className="eb-tbl-wrap" style={{ maxHeight: 'calc(100vh - 380px)' }}>
        <table className="eb-tbl">
          {src === 'sito' ? (
            <>
              <thead><tr><th style={{ width: 150 }}>Timestamp</th><th>Livello</th><th>Azione</th><th>Utente</th><th>Dettaglio</th><th>IP</th></tr></thead>
              <tbody>
                {filtered.map((l, i) => (
                  <tr key={i}>
                    <td>{l.ts}</td>
                    <td><span className={`eb-pill eb-pill--${l.livello === 'info' ? 'ok' : l.livello === 'warn' ? 'warn' : 'err'}`}>{l.livello}</span></td>
                    <td><b>{l.azione}</b></td>
                    <td>{l.utente}</td>
                    <td>{l.dettaglio}</td>
                    <td style={{ color: 'var(--fg-3)' }}>{l.ip}</td>
                  </tr>
                ))}
              </tbody>
            </>
          ) : (
            <>
              <thead><tr><th style={{ width: 170 }}>Timestamp</th><th>Livello</th><th>Codice</th><th>Impianto</th><th>Tag</th><th>Valore</th><th>Messaggio</th></tr></thead>
              <tbody>
                {filtered.map((l, i) => (
                  <tr key={i}>
                    <td>{l.ts}</td>
                    <td><span className={`eb-pill eb-pill--${l.livello === 'info' ? 'ok' : l.livello === 'warn' ? 'warn' : 'err'}`}>{l.livello}</span></td>
                    <td><b>{l.codice}</b></td>
                    <td>{l.impianto}</td>
                    <td style={{ color: 'var(--fg-3)' }}>{l.tag}</td>
                    <td>{l.valore}</td>
                    <td>{l.messaggio}</td>
                  </tr>
                ))}
              </tbody>
            </>
          )}
        </table>
      </div>
      </div>
    </div>
  );
}

window.EB_PAGES = { UtentiPage, LogPage };
