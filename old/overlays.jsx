// overlays.jsx — overlay specifici dell'app

const { Overlay, Btn, Icon, Tag, Dot, Field, Input } = window.EB_UI;
const { useState: _us, useRef: _ur, useEffect: _ue, useMemo: _um } = React;

// ─── ANAGRAFICA CLIENTE ───
function AnagraficaOverlay({ open, onClose, cliente }) {
  if (!cliente) return null;
  const rows = [
    ['Ragione sociale', cliente.ragSoc],
    ['Sede', cliente.citta],
    ['P. IVA', cliente.piva],
    ['Settore', cliente.settore],
    ['Referente', cliente.referente],
    ['Email', cliente.email],
    ['Telefono', cliente.tel],
    ['Cliente dal', cliente.clienteDal],
  ];
  return (
    <Overlay
      open={open}
      onClose={onClose}
      size="sm"
      title="Anagrafica cliente"
      subtitle={cliente.ragSoc}
      actions={<Btn kind="ghost" icon={<Icon name="download" size={12}/>}>Esporta</Btn>}
    >
      <div className="eb-anag">
        {rows.map(([l, v]) => (
          <div className="eb-anag__row" key={l}>
            <div className="eb-anag__lbl">{l}</div>
            <div className="eb-anag__val">{v}</div>
          </div>
        ))}
      </div>
    </Overlay>
  );
}

// ─── STORICO VERSIONI ───
function VersioniOverlay({ open, onClose, kind, impianto }) {
  if (!impianto) return null;
  const items = window.EB_DATA.STORICO_VERSIONI(impianto.id, kind);
  const lbl = kind === 'plc' ? 'PLC firmware' : 'EBATCH';
  return (
    <Overlay open={open} onClose={onClose} size="md"
      title={`Storico versioni · ${lbl}`}
      subtitle={`${impianto.nome} · ${impianto.plcTipo}`}
    >
      <table className="eb-tbl">
        <thead><tr><th>Versione</th><th>Data</th><th>Note</th><th></th></tr></thead>
        <tbody>
          {items.map((it, i) => (
            <tr key={it.v}>
              <td><Tag kind={i === 0 ? 'solid' : 'mute'}>{i === 0 ? 'CURRENT' : ''} {it.v}</Tag></td>
              <td>{it.data}</td>
              <td>{it.note}</td>
              <td><Btn kind="ghost" icon={<Icon name="download" size={12}/>}>changelog</Btn></td>
            </tr>
          ))}
        </tbody>
      </table>
    </Overlay>
  );
}

// ─── STORICO BACKUP ───
function BackupOverlay({ open, onClose, impianto }) {
  if (!impianto) return null;
  const items = window.EB_DATA.STORICO_BACKUP(impianto.id);
  return (
    <Overlay open={open} onClose={onClose} size="lg"
      title="Storico backup"
      subtitle={`${impianto.nome} · ${impianto.ipAddress}`}
      actions={<Btn kind="primary" icon={<Icon name="plus" size={12}/>}>Backup ora</Btn>}
    >
      <table className="eb-tbl">
        <thead><tr><th>Data/ora</th><th>Esito</th><th>Dimensione</th><th>Durata</th><th></th></tr></thead>
        <tbody>
          {items.map((b, i) => (
            <tr key={i}>
              <td>{b.data}</td>
              <td>
                <span className={`eb-pill eb-pill--${b.esito === 'ok' ? 'ok' : 'err'}`}>
                  {b.esito === 'ok' ? '✓ ok' : '✕ errore'}
                </span>
              </td>
              <td>{b.dimensione}</td>
              <td>{b.durata}</td>
              <td><Btn kind="ghost" icon={<Icon name="download" size={12}/>}>scarica</Btn></td>
            </tr>
          ))}
        </tbody>
      </table>
    </Overlay>
  );
}

// ─── STORICO ASSISTENZE ───
function AssistenzeOverlay({ open, onClose, impianto }) {
  if (!impianto) return null;
  const items = window.EB_DATA.STORICO_ASSISTENZE(impianto.id);
  const tot = items.reduce((a, b) => a + b.ore, 0);
  return (
    <Overlay open={open} onClose={onClose} size="lg"
      title="Storico assistenze"
      subtitle={`${impianto.nome} · ${tot}h totali registrate`}
      actions={<Btn kind="primary" icon={<Icon name="plus" size={12}/>}>Nuovo intervento</Btn>}
    >
      <table className="eb-tbl">
        <thead><tr><th>Data</th><th>Tecnico</th><th>Tipo</th><th>Titolo</th><th className="eb-tbl__num">Ore</th></tr></thead>
        <tbody>
          {items.map((a, i) => (
            <tr key={i}>
              <td>{a.data}</td>
              <td>{a.tecnico}</td>
              <td><span className="eb-pill">{a.tipo}</span></td>
              <td>{a.titolo}</td>
              <td className="eb-tbl__num"><b>{a.ore}h</b></td>
            </tr>
          ))}
        </tbody>
      </table>
    </Overlay>
  );
}

// ─── STORICO SOLLECITI ───
function SollecitiStoricoOverlay({ open, onClose, impianto, contratto }) {
  if (!impianto || !contratto) return null;
  const items = window.EB_DATA.STORICO_SOLLECITI(impianto.id, contratto.id);
  return (
    <Overlay open={open} onClose={onClose} size="md"
      title="Storico solleciti"
      subtitle={`${contratto.tipo} · ${impianto.nome}`}
    >
      {items.length === 0 ? (
        <div style={{ padding: 24, textAlign: 'center', color: 'var(--fg-3)', fontFamily: 'var(--mono)', fontSize: 11, letterSpacing: '.06em', textTransform: 'uppercase' }}>
          Nessun sollecito inviato
        </div>
      ) : (
        <table className="eb-tbl">
          <thead><tr><th>Data</th><th>Oggetto</th><th>Stato</th></tr></thead>
          <tbody>
            {items.map((s, i) => (
              <tr key={i}>
                <td>{s.data}</td>
                <td>{s.oggetto}</td>
                <td><span className={`eb-pill ${s.stato === 'aperto' ? 'eb-pill--ok' : 'eb-pill--mute'}`}>{s.stato}</span></td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </Overlay>
  );
}

// ─── EMAIL SOLLECITO (full-screen) ───
function MailSollecitoOverlay({ open, onClose, impianto, cliente, contratto, onSent }) {
  const [to, setTo] = _us(cliente?.email || '');
  const [cc, setCc] = _us('amministrazione@elettrondata.it');
  const [subj, setSubj] = _us('');
  const [body, setBody] = _us('');
  const [sent, setSent] = _us(false);

  _ue(() => {
    if (!open || !cliente || !contratto) return;
    setTo(cliente.email);
    setCc('amministrazione@elettrondata.it');
    setSubj(`Sollecito di pagamento — Contratto ${contratto.tipo} ${impianto?.nome || ''}`);
    setBody(
`Spett.le ${cliente.ragSoc},
alla c.a. ${cliente.referente}

con la presente Vi sollecitiamo il pagamento del contratto in oggetto:

  • Tipo contratto:   ${contratto.tipo}
  • Riferimento:      ${impianto?.nome || ''} (${impianto?.id || ''})
  • Importo:          € ${contratto.prezzo.toLocaleString('it-IT')}
  • Data attivazione: ${contratto.dataAttivazione}
  • Data scadenza:    ${contratto.dataScadenza}
  • Stato:            ${contratto.pagato ? 'PAGATO' : 'NON SALDATO'}

Vi preghiamo di provvedere al saldo entro 7 giorni dalla ricezione di questa
comunicazione. Per qualsiasi chiarimento, restiamo a Vostra disposizione.

Cordiali saluti,

Amministrazione Elettrondata S.r.l.
amministrazione@elettrondata.it · +39 030 1234567`
    );
    setSent(false);
  }, [open, cliente, contratto, impianto]);

  if (!open || !cliente || !contratto) return null;

  const send = () => {
    setSent(true);
    setTimeout(() => {
      onSent && onSent();
      onClose && onClose();
    }, 900);
  };

  return (
    <Overlay open={open} onClose={onClose} size="full"
      title="Sollecito di pagamento"
      subtitle={`Template precompilato · ${cliente.ragSoc} · ${contratto.tipo}`}
      actions={
        <>
          <Btn kind="ghost">Salva bozza</Btn>
          <Btn kind="ghost" icon={<Icon name="history" size={12}/>}>Template</Btn>
        </>
      }
    >
      <div className="eb-mail">
        <div className="eb-mail__hdgrid">
          <div>Da</div>
          <div>amministrazione@elettrondata.it</div>
          <div>A</div>
          <div><input value={to} onChange={(e) => setTo(e.target.value)}/></div>
          <div>Cc</div>
          <div><input value={cc} onChange={(e) => setCc(e.target.value)}/></div>
          <div>Oggetto</div>
          <div><input value={subj} onChange={(e) => setSubj(e.target.value)}/></div>
        </div>
        <textarea
          className="eb-mail__body"
          value={body}
          onChange={(e) => setBody(e.target.value)}
        />
        <footer className="eb-mail__foot">
          <div className="eb-mail__sentbar">
            <Tag kind={contratto.pagato ? 'ok' : 'err'}>
              {contratto.pagato ? 'PAGATO' : 'NON SALDATO'}
            </Tag>
            <span>·</span>
            <span>Solleciti precedenti: <b>{contratto.solleciti}</b></span>
            <span>·</span>
            <span>Allegati: <b>0</b></span>
          </div>
          <div style={{ display: 'flex', gap: 10 }}>
            <Btn kind="ghost" onClick={onClose}>Annulla</Btn>
            <Btn kind="primary" onClick={send} disabled={sent}
              icon={<Icon name="send" size={12}/>}>
              {sent ? 'Inviato ✓' : 'Invia sollecito'}
            </Btn>
          </div>
        </footer>
      </div>
    </Overlay>
  );
}

// ─── FILE ALLEGATI (full-screen, drag&drop + preview) ───
function MockPdfPreview({ file, cliente, impianto }) {
  return (
    <div className="eb-pdf">
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: 14 }}>
        <div>
          <h1>{file?.nome.replace(/\.[^.]+$/, '') || 'Documento'}</h1>
          <div style={{ fontSize: 9, color: 'var(--fg-3)', marginTop: 2 }}>Elettrondata S.r.l. · doc.ID {impianto?.id?.toUpperCase()}-{(file?.nome||'').split('.')[0]}</div>
        </div>
        <div style={{ fontFamily: 'var(--mono)', fontSize: 9, textAlign: 'right' }}>
          Pag. 1 di 12<br/>
          {file?.data}
        </div>
      </div>
      <h2>Cliente</h2>
      <table>
        <tbody>
          <tr><td style={{ width: 130, color: 'var(--fg-3)' }}>Ragione sociale</td><td>{cliente?.ragSoc}</td></tr>
          <tr><td style={{ color: 'var(--fg-3)' }}>P. IVA</td><td>{cliente?.piva}</td></tr>
          <tr><td style={{ color: 'var(--fg-3)' }}>Sede</td><td>{cliente?.citta}</td></tr>
          <tr><td style={{ color: 'var(--fg-3)' }}>Referente</td><td>{cliente?.referente}</td></tr>
        </tbody>
      </table>
      <h2>Impianto</h2>
      <table>
        <tbody>
          <tr><td style={{ width: 130, color: 'var(--fg-3)' }}>Identificativo</td><td>{impianto?.id?.toUpperCase()} — {impianto?.nome}</td></tr>
          <tr><td style={{ color: 'var(--fg-3)' }}>PLC</td><td>{impianto?.plcTipo}</td></tr>
          <tr><td style={{ color: 'var(--fg-3)' }}>IP</td><td>{impianto?.ipAddress}</td></tr>
          <tr><td style={{ color: 'var(--fg-3)' }}>Installato</td><td>{impianto?.installato}</td></tr>
        </tbody>
      </table>
      <h2>Note tecniche</h2>
      <p style={{ fontSize: 10, lineHeight: 1.7, margin: 0 }}>
        Il presente documento riepiloga le configurazioni rilevate sull'impianto in oggetto
        al momento dell'ultima sessione di service. Tutti i parametri sono stati verificati
        con il PLC in modalità RUN e con la console EBATCH connessa al canale di gestione
        TLS dedicato.
      </p>
      <p style={{ fontSize: 10, lineHeight: 1.7, marginTop: 8 }}>
        Eventuali modifiche successive devono essere concordate con il referente Elettrondata
        e tracciate sul gestionale interno tramite ticket. Il documento ha valore tecnico e
        non costituisce variazione contrattuale.
      </p>
      <div className="eb-pdf__sig">
        <div className="eb-pdf__sig-line">Tecnico Elettrondata</div>
        <div className="eb-pdf__sig-line">Cliente / Referente</div>
      </div>
    </div>
  );
}

function FilesOverlay({ open, onClose, impianto, cliente }) {
  const [files, setFiles] = _us([]);
  const [selected, setSelected] = _us(null);
  const [over, setOver] = _us(false);
  const [showHist, setShowHist] = _us(false);

  _ue(() => {
    if (open && impianto) {
      const init = window.EB_DATA.FILES_ALLEGATI(impianto.id);
      setFiles(init);
      setSelected(init[0] || null);
    }
  }, [open, impianto]);

  if (!open || !impianto) return null;

  const onDrop = (e) => {
    e.preventDefault();
    setOver(false);
    const dropped = Array.from(e.dataTransfer.files || []).map(f => ({
      nome: f.name,
      tipo: f.name.split('.').pop().toLowerCase(),
      size: `${(f.size / 1024 / 1024).toFixed(2)} MB`,
      data: new Date().toISOString().slice(0, 10),
      _new: true,
    }));
    if (dropped.length === 0) {
      // simula drop
      const fake = { nome: `Nuovo_documento_${Date.now()}.pdf`, tipo: 'pdf', size: '1.4 MB', data: new Date().toISOString().slice(0, 10), _new: true };
      setFiles([fake, ...files]);
      setSelected(fake);
    } else {
      setFiles([...dropped, ...files]);
      setSelected(dropped[0]);
    }
  };

  return (
    <Overlay open={open} onClose={onClose} size="full"
      title="File & allegati"
      subtitle={`${impianto.nome} · ${files.length} documenti`}
      actions={
        <>
          <Btn kind="ghost" icon={<Icon name="history" size={12}/>} onClick={() => setShowHist(true)}>Storico</Btn>
          <Btn kind="primary" icon={<Icon name="upload" size={12}/>}>Carica file</Btn>
        </>
      }
    >
      <div className="eb-files">
        <div className="eb-files__list">
          <div
            className={`eb-files__drop ${over ? 'is-over' : ''}`}
            onDragOver={(e) => { e.preventDefault(); setOver(true); }}
            onDragLeave={() => setOver(false)}
            onDrop={onDrop}
          >
            <div className="eb-files__drop-inner">
              <Icon name="upload" size={20}/>
              <div style={{ fontFamily: 'var(--mono)', fontSize: 11, letterSpacing: '.06em', textTransform: 'uppercase' }}>
                Trascina qui i file
              </div>
              <div style={{ fontSize: 11, color: 'var(--fg-3)' }}>
                o clicca per selezionare · max 200 MB
              </div>
            </div>
          </div>
          <div className="eb-files__items">
            {files.map((f, i) => (
              <button
                key={i}
                className={`eb-files__item ${selected === f ? 'is-active' : ''}`}
                onClick={() => setSelected(f)}
              >
                <span className="eb-files__item-icon">
                  <span style={{ fontFamily: 'var(--mono)', fontSize: 9, letterSpacing: '.05em', textTransform: 'uppercase' }}>{f.tipo}</span>
                </span>
                <div className="eb-files__item-info">
                  <div className="eb-files__item-name">{f.nome}</div>
                  <div className="eb-files__item-meta">{f.size} · {f.data}{f._new ? ' · NEW' : ''}</div>
                </div>
              </button>
            ))}
          </div>
        </div>
        <div className="eb-files__preview">
          <div className="eb-files__preview-hd">
            <div>
              <div style={{ fontSize: 13, fontWeight: 500 }}>{selected?.nome || '—'}</div>
              <div style={{ fontFamily: 'var(--mono)', fontSize: 10, color: 'var(--fg-3)', marginTop: 2 }}>
                {selected?.size} · caricato il {selected?.data}
              </div>
            </div>
            <div style={{ display: 'flex', gap: 8 }}>
              <Btn kind="ghost" icon={<Icon name="download" size={12}/>}>Scarica</Btn>
              <Btn kind="ghost" icon={<Icon name="x" size={12}/>}>Elimina</Btn>
            </div>
          </div>
          <div className="eb-files__preview-body">
            {selected ? (
              <MockPdfPreview file={selected} cliente={cliente} impianto={impianto}/>
            ) : (
              <div style={{ textAlign: 'center', color: 'var(--fg-3)', padding: 60 }}>
                Seleziona un file per la preview
              </div>
            )}
          </div>
        </div>
      </div>

      <Overlay open={showHist} onClose={() => setShowHist(false)} size="md"
        title="Storico file allegati"
        subtitle={`Tutti i caricamenti per ${impianto.nome}`}
      >
        <table className="eb-tbl">
          <thead><tr><th>File</th><th>Tipo</th><th>Caricato da</th><th>Data</th></tr></thead>
          <tbody>
            {files.concat([
              { nome: 'Vecchio_schema_2023.pdf', tipo: 'pdf' },
              { nome: 'Backup_pre_upgrade.zip', tipo: 'zip' },
            ]).map((f, i) => (
              <tr key={i}>
                <td>{f.nome}</td>
                <td><span className="eb-pill">{f.tipo}</span></td>
                <td>{['m.bianchi', 'a.ferrari', 's.marini'][i % 3]}</td>
                <td>{f.data || '2025-08-12'}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </Overlay>
    </Overlay>
  );
}

window.EB_OVERLAYS = {
  AnagraficaOverlay, VersioniOverlay, BackupOverlay,
  AssistenzeOverlay, SollecitiStoricoOverlay,
  MailSollecitoOverlay, FilesOverlay,
};
