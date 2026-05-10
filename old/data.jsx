// data.jsx — mock data realistico per EBATCH

const CLIENTI = [
  { id: 'c01', ragSoc: 'Lamiere Padane S.p.A.', citta: 'Brescia', piva: '02145890174', referente: 'Ing. Marco Rossi', email: 'm.rossi@lamierepadane.it', tel: '+39 030 2345678', settore: 'Carpenteria metallica', clienteDal: '2019-03-12' },
  { id: 'c02', ragSoc: 'Officine Meccaniche Veneto', citta: 'Treviso', piva: '03891245019', referente: 'Geom. Luca Benetton', email: 'benetton@omveneto.it', tel: '+39 0422 887766', settore: 'Lavorazioni meccaniche', clienteDal: '2020-09-04' },
  { id: 'c03', ragSoc: 'Acciaierie Lombarde S.r.l.', citta: 'Lecco', piva: '01298734019', referente: 'Dott. Giorgio Fumagalli', email: 'g.fumagalli@acciaielombarde.com', tel: '+39 0341 556677', settore: 'Siderurgia', clienteDal: '2017-06-22' },
  { id: 'c04', ragSoc: 'Plasticform Emilia', citta: 'Modena', piva: '04567890365', referente: 'Sig. Andrea Manzini', email: 'a.manzini@plasticform.it', tel: '+39 059 334411', settore: 'Stampaggio plastica', clienteDal: '2021-02-15' },
  { id: 'c05', ragSoc: 'CTM Componenti S.p.A.', citta: 'Torino', piva: '07823456012', referente: 'Ing. Paola Giraudo', email: 'p.giraudo@ctmcomp.it', tel: '+39 011 778899', settore: 'Automotive Tier-2', clienteDal: '2018-11-08' },
  { id: 'c06', ragSoc: 'Vetreria San Giobbe', citta: 'Murano (VE)', piva: '02718394027', referente: 'Sig. Roberto Pavan', email: 'pavan@sangiobbe.it', tel: '+39 041 5274411', settore: 'Lavorazione vetro', clienteDal: '2022-04-01' },
  { id: 'c07', ragSoc: 'Tessile Bergamasca', citta: 'Bergamo', piva: '03456789016', referente: 'Sig.ra Elena Locatelli', email: 'locatelli@tessilebg.it', tel: '+39 035 223344', settore: 'Tessile industriale', clienteDal: '2016-01-19' },
  { id: 'c08', ragSoc: 'Chimica del Sebino', citta: 'Iseo (BS)', piva: '01890234017', referente: 'Dr. Stefano Belotti', email: 's.belotti@chimicasebino.com', tel: '+39 030 9876543', settore: 'Chimica fine', clienteDal: '2019-07-30' },
  { id: 'c09', ragSoc: 'Frigotecnica Adriatica', citta: 'Pesaro', piva: '02349876041', referente: 'Geom. Davide Marotti', email: 'd.marotti@frigoadr.it', tel: '+39 0721 445566', settore: 'Refrigerazione industriale', clienteDal: '2020-05-11' },
  { id: 'c10', ragSoc: 'Pastificio Don Camillo', citta: 'Parma', piva: '04123987034', referente: 'Sig. Lorenzo Fontana', email: 'fontana@doncamillo.it', tel: '+39 0521 998877', settore: 'Food processing', clienteDal: '2021-10-20' },
  { id: 'c11', ragSoc: 'Marmi del Carrarese', citta: 'Carrara', piva: '00876543012', referente: 'Sig. Massimo Bertolucci', email: 'bertolucci@marmicarr.it', tel: '+39 0585 112233', settore: 'Lavorazione marmo', clienteDal: '2018-03-28' },
  { id: 'c12', ragSoc: 'Cementi Apuani S.p.A.', citta: 'Massa', piva: '01567823049', referente: 'Ing. Federica Conti', email: 'f.conti@cementiapuani.it', tel: '+39 0585 667788', settore: 'Cemento e calce', clienteDal: '2015-09-14' },
  { id: 'c13', ragSoc: 'Cartiera Toscana S.r.l.', citta: 'Lucca', piva: '02987654031', referente: 'Sig. Paolo Brunetti', email: 'brunetti@cartoscana.it', tel: '+39 0583 445522', settore: 'Cartaria', clienteDal: '2017-12-03' },
  { id: 'c14', ragSoc: 'Conserve del Sud', citta: 'Salerno', piva: '03456712098', referente: 'Sig.ra Maria Esposito', email: 'esposito@conservesud.it', tel: '+39 089 332211', settore: 'Conserviero', clienteDal: '2022-08-17' },
  { id: 'c15', ragSoc: 'Galvanica Trentina', citta: 'Trento', piva: '02109876045', referente: 'Ing. Hans Müller', email: 'h.mueller@galvtn.it', tel: '+39 0461 887766', settore: 'Trattamenti superficiali', clienteDal: '2019-11-25' },
];

const PLC_TIPI = [
  'Siemens S7-1500', 'Siemens S7-1200', 'Siemens S7-300',
  'Allen-Bradley CompactLogix 5380', 'Allen-Bradley ControlLogix 5580',
  'Beckhoff CX5140', 'Beckhoff CX2040',
  'Schneider M580', 'Schneider M340',
  'Omron NX1P2', 'Mitsubishi FX5U',
];

function vSemver(seed) {
  const r = (n) => Math.floor((Math.sin(seed * 9301 + n * 49297) * 233280) % 1000 + 1000) % 100;
  return `${1 + (r(1) % 4)}.${r(2) % 20}.${r(3) % 30}`;
}

const IMPIANTI = [];
let _ix = 0;
CLIENTI.forEach((c, ci) => {
  const n = 1 + (ci % 3);
  for (let i = 0; i < n; i++) {
    _ix++;
    const id = `i${String(_ix).padStart(3, '0')}`;
    const plcVer = vSemver(_ix);
    const ebVer = `2.${(_ix % 9) + 4}.${(_ix * 7) % 30}`;
    const online = (_ix * 7) % 9 !== 0;
    IMPIANTI.push({
      id,
      clienteId: c.id,
      nome: ['Linea A', 'Linea B', 'Reparto Confezionamento', 'Linea Principale', 'Cella Robotica 1', 'Stazione Test', 'Forno 2'][(_ix + i) % 7],
      plcTipo: PLC_TIPI[(_ix + ci) % PLC_TIPI.length],
      plcVer,
      ebatchVer: ebVer,
      online,
      heartbeatSec: online ? (_ix % 12) + 1 : null,
      ipAddress: `10.${20 + ci}.${10 + i}.${100 + (_ix % 50)}`,
      installato: `20${17 + (_ix % 8)}-${String(1 + (_ix % 12)).padStart(2,'0')}-${String(1 + (_ix * 3 % 28)).padStart(2,'0')}`,
      ultimoBackup: online
        ? `2026-04-${String(20 + (_ix % 9)).padStart(2,'0')} ${String(_ix % 24).padStart(2,'0')}:${String((_ix*7) % 60).padStart(2,'0')}`
        : `2026-03-${String(10 + (_ix % 18)).padStart(2,'0')} 04:00`,
      backupOk: (_ix % 11) !== 0,
      oreAssistenzaTot: 12 + (_ix * 3) % 180,
    });
  }
});

const STORICO_VERSIONI = (impId, kind) => {
  // genera 4-6 release plausibili
  const out = [];
  const base = kind === 'plc' ? '3' : '2';
  const releases = 5 + (impId.charCodeAt(2) % 3);
  for (let i = 0; i < releases; i++) {
    out.push({
      v: `${base}.${i}.${(i * 7 + 3) % 30}`,
      data: `202${1 + (i % 5)}-${String(1 + i*2 % 12).padStart(2,'0')}-${String(5 + i*5 % 25).padStart(2,'0')}`,
      note: ['Hotfix sicurezza', 'Major release', 'Ottimizzazione IO', 'Patch ricetta', 'Aggiornamento driver', 'Nuova UI HMI'][i % 6],
    });
  }
  return out.reverse();
};

const STORICO_BACKUP = (impId) => {
  const out = [];
  for (let i = 0; i < 14; i++) {
    const ok = (impId.charCodeAt(2) + i) % 7 !== 0;
    const d = new Date(2026, 3, 28 - i, 3, 0); // aprile=3
    out.push({
      data: d.toISOString().slice(0, 16).replace('T', ' '),
      esito: ok ? 'ok' : 'errore',
      dimensione: `${(0.8 + (i * 0.13) % 2.4).toFixed(2)} GB`,
      durata: `${4 + (i * 3) % 11}m ${(i * 7) % 60}s`,
    });
  }
  return out;
};

const STORICO_ASSISTENZE = (impId) => {
  const tit = [
    'Errore comunicazione PLC',
    'Aggiornamento firmware EBATCH',
    'Taratura ricetta linea',
    'Sostituzione modulo IO analogico',
    'Configurazione nuova ricetta',
    'Anomalia su sensore di livello',
    'Backup di emergenza post-blackout',
    'Formazione operatori',
  ];
  const out = [];
  for (let i = 0; i < 9; i++) {
    out.push({
      data: `2026-0${1 + (i % 4)}-${String(3 + i*3 % 25).padStart(2,'0')}`,
      tecnico: ['M. Bianchi', 'A. Ferrari', 'L. De Santis', 'S. Marini'][i % 4],
      titolo: tit[(i + impId.charCodeAt(2)) % tit.length],
      ore: 1 + (i * 2 + 1) % 9,
      tipo: ['Remoto', 'On-site', 'Remoto', 'Telefono'][i % 4],
    });
  }
  return out;
};

const CONTRATTI = (impId) => {
  const seed = impId.charCodeAt(2) + impId.charCodeAt(3);
  return [
    {
      id: 'lic',
      tipo: 'Licenza',
      stato: seed % 5 === 0 ? 'scaduto' : 'attivo',
      pagato: seed % 4 !== 0,
      prezzo: 4800 + (seed * 100) % 3200,
      dataAttivazione: '2024-01-15',
      dataScadenza: '2026-12-31',
      solleciti: seed % 4 === 0 ? 2 : 0,
    },
    {
      id: 'man',
      tipo: 'Manutenzione',
      stato: 'attivo',
      pagato: seed % 3 !== 0,
      prezzo: 2400 + (seed * 80) % 1500,
      dataAttivazione: '2025-03-01',
      dataScadenza: '2026-08-15',
      solleciti: seed % 3 === 0 ? 1 : 0,
    },
    {
      id: 'ass',
      tipo: 'Assistenza',
      stato: seed % 6 === 0 ? 'in scadenza' : 'attivo',
      pagato: seed % 5 !== 1,
      prezzo: 1800 + (seed * 60) % 1200,
      dataAttivazione: '2025-09-10',
      dataScadenza: '2026-09-09',
      solleciti: seed % 7 === 0 ? 3 : 0,
    },
  ];
};

const STORICO_SOLLECITI = (impId, contrId) => {
  const n = (impId.charCodeAt(2) + contrId.charCodeAt(0)) % 4;
  const out = [];
  for (let i = 0; i < n; i++) {
    out.push({
      data: `2026-0${1 + (i % 4)}-${String(5 + i * 6).padStart(2,'0')}`,
      oggetto: 'Sollecito di pagamento contratto',
      mittente: 'amministrazione@elettrondata.it',
      stato: i === n - 1 ? 'inviato' : 'aperto',
    });
  }
  return out;
};

const FILES_ALLEGATI = (impId) => {
  const tipi = [
    { nome: 'Schema_elettrico_Q1.pdf', tipo: 'pdf', size: '2.4 MB', data: '2026-04-12' },
    { nome: 'Manuale_PLC_S7-1500.pdf', tipo: 'pdf', size: '8.1 MB', data: '2025-11-03' },
    { nome: 'Ricetta_Linea_A.csv', tipo: 'csv', size: '34 KB', data: '2026-04-22' },
    { nome: 'Verbale_collaudo.pdf', tipo: 'pdf', size: '1.2 MB', data: '2025-09-18' },
    { nome: 'Foto_quadro_DCS.jpg', tipo: 'img', size: '3.7 MB', data: '2026-02-14' },
    { nome: 'Backup_config_2026Q1.zip', tipo: 'zip', size: '120 MB', data: '2026-03-31' },
  ];
  return tipi.slice(0, 3 + (impId.charCodeAt(2) % 4));
};

const UTENTI_SISTEMA = [
  { id: 'u1', nome: 'Marco Bianchi', email: 'm.bianchi@elettrondata.it', ruolo: 'Admin', stato: 'attivo', ultimoAccesso: '2026-04-29 09:14' },
  { id: 'u2', nome: 'Andrea Ferrari', email: 'a.ferrari@elettrondata.it', ruolo: 'Tecnico', stato: 'attivo', ultimoAccesso: '2026-04-29 08:42' },
  { id: 'u3', nome: 'Luca De Santis', email: 'l.desantis@elettrondata.it', ruolo: 'Tecnico', stato: 'attivo', ultimoAccesso: '2026-04-28 17:55' },
  { id: 'u4', nome: 'Silvia Marini', email: 's.marini@elettrondata.it', ruolo: 'Amministrazione', stato: 'attivo', ultimoAccesso: '2026-04-29 07:30' },
  { id: 'u5', nome: 'Paolo Tagliabue', email: 'p.tagliabue@elettrondata.it', ruolo: 'Commerciale', stato: 'sospeso', ultimoAccesso: '2026-04-15 11:02' },
  { id: 'u6', nome: 'Chiara Rinaldi', email: 'c.rinaldi@elettrondata.it', ruolo: 'Viewer', stato: 'attivo', ultimoAccesso: '2026-04-29 10:01' },
  { id: 'u7', nome: 'Giorgio Pellegrini', email: 'g.pellegrini@elettrondata.it', ruolo: 'Tecnico', stato: 'invitato', ultimoAccesso: '—' },
  { id: 'u8', nome: 'Lamiere Padane S.p.A.', email: 'm.rossi@lamierepadane.it', ruolo: 'Cliente', stato: 'attivo', ultimoAccesso: '2026-04-29 11:22', clienteId: 'c01' },
  { id: 'u9', nome: 'Acciaierie Lombarde', email: 'service@acciaierielombarde.it', ruolo: 'Cliente', stato: 'attivo', ultimoAccesso: '2026-04-28 14:08', clienteId: 'c03' },
  { id: 'u10', nome: 'Officine Meccaniche Veneto', email: 'benetton@omveneto.it', ruolo: 'Cliente', stato: 'invitato', ultimoAccesso: '—', clienteId: 'c02' },
];

const PERMESSI_MATRIX = [
  { area: 'Dashboard admin',    admin: 'RW', tecnico: 'RW', amministrazione: 'R',  commerciale: 'R',  viewer: 'R',  cliente: '—'  },
  { area: 'Vista Cliente',      admin: 'RW', tecnico: 'R',  amministrazione: 'R',  commerciale: 'R',  viewer: '—', cliente: 'R'  },
  { area: 'Clienti & Impianti', admin: 'RW', tecnico: 'RW', amministrazione: 'R',  commerciale: 'RW', viewer: 'R',  cliente: '—'  },
  { area: 'Contratti',          admin: 'RW', tecnico: 'R',  amministrazione: 'RW', commerciale: 'RW', viewer: '—', cliente: 'R'  },
  { area: 'Licenze',            admin: 'RW', tecnico: 'R',  amministrazione: 'RW', commerciale: 'RW', viewer: 'R',  cliente: 'R'  },
  { area: 'Solleciti & Email',  admin: 'RW', tecnico: '—', amministrazione: 'RW', commerciale: 'RW', viewer: '—', cliente: '—' },
  { area: 'File & Allegati',    admin: 'RW', tecnico: 'RW', amministrazione: 'R',  commerciale: 'R',  viewer: 'R',  cliente: 'R'  },
  { area: 'Backup',             admin: 'RW', tecnico: 'RW', amministrazione: '—', commerciale: '—', viewer: 'R',  cliente: '—' },
  { area: 'API EBATCH',         admin: 'RW', tecnico: 'RW', amministrazione: '—', commerciale: '—', viewer: '—', cliente: '—' },
  { area: 'Log sistema',        admin: 'RW', tecnico: 'R',  amministrazione: 'R',  commerciale: '—', viewer: '—', cliente: '—' },
  { area: 'Gestione utenti',    admin: 'RW', tecnico: '—', amministrazione: '—', commerciale: '—', viewer: '—', cliente: '—' },
];

const LOG_SITO = (() => {
  const azioni = [
    ['LOGIN',      'Login utente', 'info'],
    ['LOGOUT',     'Logout utente', 'info'],
    ['UPDATE',     'Aggiornata anagrafica cliente', 'info'],
    ['CREATE',     'Creato nuovo impianto', 'info'],
    ['DELETE',     'Eliminato file allegato', 'warn'],
    ['MAIL_SEND',  'Inviato sollecito di pagamento', 'info'],
    ['CONTRACT',   'Modificato contratto', 'info'],
    ['BACKUP_REQ', 'Richiesto backup manuale', 'info'],
    ['LOGIN_FAIL', 'Tentativo di login fallito', 'error'],
    ['PERM_CHANGE','Modificati permessi utente', 'warn'],
    ['API_CALL',   'Chiamata API esterna', 'info'],
  ];
  const utenti = ['m.bianchi', 'a.ferrari', 'l.desantis', 's.marini', 'c.rinaldi', 'sistema'];
  const out = [];
  for (let i = 0; i < 80; i++) {
    const a = azioni[(i * 3) % azioni.length];
    const h = String(23 - (i % 24)).padStart(2,'0');
    const m = String((i * 7) % 60).padStart(2,'0');
    const s = String((i * 11) % 60).padStart(2,'0');
    const day = 29 - Math.floor(i / 12);
    out.push({
      ts: `2026-04-${String(Math.max(day,1)).padStart(2,'0')} ${h}:${m}:${s}`,
      livello: a[2],
      azione: a[0],
      utente: utenti[i % utenti.length],
      dettaglio: a[1],
      ip: `10.0.${(i*3) % 255}.${(i*7) % 255}`,
    });
  }
  return out;
})();

const LOG_EBATCH = (() => {
  const eventi = [
    ['HEARTBEAT_OK', 'Heartbeat ricevuto', 'info'],
    ['PLC_READ',     'Lettura tag PLC', 'info'],
    ['PLC_WRITE',    'Scrittura tag PLC', 'info'],
    ['BATCH_START',  'Avviato batch produttivo', 'info'],
    ['BATCH_END',    'Concluso batch produttivo', 'info'],
    ['ALARM',        'Allarme da impianto', 'warn'],
    ['COMM_LOST',    'Persa comunicazione PLC', 'error'],
    ['COMM_OK',      'Ripristinata comunicazione PLC', 'info'],
    ['RECIPE_LOAD',  'Caricata ricetta', 'info'],
    ['BACKUP_DONE',  'Backup completato', 'info'],
    ['BACKUP_FAIL',  'Backup fallito', 'error'],
    ['CONFIG_PUSH',  'Aggiornata configurazione remota', 'info'],
  ];
  const impianti = IMPIANTI.slice(0, 8).map(i => i.id);
  const out = [];
  for (let i = 0; i < 120; i++) {
    const e = eventi[(i * 5) % eventi.length];
    const h = String(23 - (i % 24)).padStart(2,'0');
    const m = String((i * 13) % 60).padStart(2,'0');
    const s = String((i * 17) % 60).padStart(2,'0');
    const day = 29 - Math.floor(i / 18);
    out.push({
      ts: `2026-04-${String(Math.max(day,1)).padStart(2,'0')} ${h}:${m}:${s}.${String((i*23)%1000).padStart(3,'0')}`,
      livello: e[2],
      codice: e[0],
      impianto: impianti[i % impianti.length],
      tag: ['T101_TEMP', 'P_LINEA_2', 'V_OUTLET', 'COND_AIR', 'LV_SILO'][i % 5],
      valore: (i * 13.7 % 200).toFixed(2),
      messaggio: e[1],
    });
  }
  return out;
})();

window.EB_DATA = {
  CLIENTI, IMPIANTI, STORICO_VERSIONI, STORICO_BACKUP, STORICO_ASSISTENZE,
  CONTRATTI, STORICO_SOLLECITI, FILES_ALLEGATI,
  UTENTI_SISTEMA, PERMESSI_MATRIX, LOG_SITO, LOG_EBATCH,
};

// ─── LICENZE: una licenza può coprire 1, alcuni o TUTTI gli impianti del cliente ───
const LICENZE = [];
let _lx = 0;
CLIENTI.forEach((c) => {
  const impCl = IMPIANTI.filter(i => i.clienteId === c.id);
  if (impCl.length === 0) return;
  const seed = c.id.charCodeAt(2) + c.id.charCodeAt(1);
  const mode = seed % 3; // 0: tutti, 1: per-impianto, 2: misto
  if (mode === 0) {
    _lx++;
    LICENZE.push({
      id: `L${String(_lx).padStart(3,'0')}`,
      clienteId: c.id,
      tipo: 'Site License',
      copertura: 'Tutti gli impianti',
      impianti: impCl.map(i => i.id),
      moduli: ['EBATCH Core', 'API v3', 'Backup Cloud', 'Multi-PLC'],
      seats: 8 + (seed % 6),
      prezzo: 7800 + (seed * 90) % 4200,
      pagato: seed % 4 !== 0,
      dataAttivazione: '2024-06-01',
      dataScadenza: `2026-${String(6 + (seed % 6)).padStart(2,'0')}-30`,
      stato: seed % 7 === 0 ? 'in scadenza' : 'attiva',
    });
  } else if (mode === 1) {
    impCl.forEach((imp, k) => {
      _lx++;
      LICENZE.push({
        id: `L${String(_lx).padStart(3,'0')}`,
        clienteId: c.id,
        tipo: 'Per-Plant License',
        copertura: imp.nome,
        impianti: [imp.id],
        moduli: ['EBATCH Core', 'API v3'],
        seats: 3,
        prezzo: 3200 + (k * 250),
        pagato: (seed + k) % 3 !== 0,
        dataAttivazione: '2024-09-15',
        dataScadenza: `2026-${String(3 + ((seed+k) % 9)).padStart(2,'0')}-20`,
        stato: (seed+k) % 6 === 0 ? 'in scadenza' : 'attiva',
      });
    });
  } else {
    if (impCl.length >= 2) {
      _lx++;
      LICENZE.push({
        id: `L${String(_lx).padStart(3,'0')}`,
        clienteId: c.id,
        tipo: 'Multi-Plant License',
        copertura: `${impCl.slice(0,-1).map(i=>i.nome).join(' + ')}`,
        impianti: impCl.slice(0,-1).map(i => i.id),
        moduli: ['EBATCH Core', 'API v3', 'Backup Cloud'],
        seats: 5,
        prezzo: 5600,
        pagato: true,
        dataAttivazione: '2025-01-10',
        dataScadenza: '2026-12-31',
        stato: 'attiva',
      });
      _lx++;
      const last = impCl[impCl.length-1];
      LICENZE.push({
        id: `L${String(_lx).padStart(3,'0')}`,
        clienteId: c.id,
        tipo: 'Per-Plant License',
        copertura: last.nome,
        impianti: [last.id],
        moduli: ['EBATCH Core'],
        seats: 2,
        prezzo: 2800,
        pagato: false,
        dataAttivazione: '2025-08-01',
        dataScadenza: '2026-05-15',
        stato: 'in scadenza',
      });
    } else {
      _lx++;
      LICENZE.push({
        id: `L${String(_lx).padStart(3,'0')}`,
        clienteId: c.id,
        tipo: 'Per-Plant License',
        copertura: impCl[0].nome,
        impianti: [impCl[0].id],
        moduli: ['EBATCH Core', 'API v3'],
        seats: 3, prezzo: 3400, pagato: true,
        dataAttivazione: '2025-02-10', dataScadenza: '2026-08-30',
        stato: 'attiva',
      });
    }
  }
});

window.EB_DATA.LICENZE = LICENZE;
window.EB_DATA.LICENZE_DI_IMPIANTO = (impId) => LICENZE.filter(l => l.impianti.includes(impId));
window.EB_DATA.LICENZE_DI_CLIENTE = (clId) => LICENZE.filter(l => l.clienteId === clId);
window.EB_DATA.GIORNI_A_SCADENZA = (data) => {
  const d = new Date(data); const now = new Date('2026-04-29');
  return Math.round((d - now) / 86400000);
};

// utente cliente demo
window.EB_DATA.UTENTE_CLIENTE_DEMO = { clienteId: 'c01' };

// catalogo KPI selezionabili per il dashboard admin
window.EB_DATA.KPI_CATALOG = [
  { id: 'plc',     lbl: 'Versione PLC',      group: 'Sistema',    accent: 'teal',    default: true },
  { id: 'eb',      lbl: 'Versione EBATCH',   group: 'Sistema',    accent: 'primary', default: true },
  { id: 'ass',     lbl: 'Ore assistenza',    group: 'Service',    accent: 'accent',  default: true },
  { id: 'backup',  lbl: 'Ultimo backup',     group: 'Operations', accent: 'violet',  default: true },
  { id: 'files',   lbl: 'File & allegati',   group: 'Documenti',  accent: 'pink',    default: true },
  { id: 'api',     lbl: 'API endpoint',      group: 'Sistema',    accent: 'lime',    default: true },
  { id: 'licenze', lbl: 'Licenze attive',    group: 'Contratti',  accent: 'primary', default: false },
  { id: 'idImp',   lbl: 'ID impianto & rete',group: 'Sistema',    accent: 'teal',    default: false },
  { id: 'alarms',  lbl: 'Allarmi 24h',       group: 'Operations', accent: 'accent',  default: false },
  { id: 'uptime',  lbl: 'Uptime mensile',    group: 'Operations', accent: 'lime',    default: false },
];
