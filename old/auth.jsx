// auth.jsx — login + registrazione
const { Btn, Field, Input, Icon } = window.EB_UI;
const { useState: _useState } = React;

function AuthPage({ onLogin }) {
  const [tab, setTab] = _useState('login');
  const [email, setEmail] = _useState('m.bianchi@elettrondata.it');
  const [pw, setPw] = _useState('••••••••');
  const [showPw, setShowPw] = _useState(false);
  const [remember, setRemember] = _useState(true);
  const [twoFa, setTwoFa] = _useState(true);
  const [errors, setErrors] = _useState({});
  const [regNome, setRegNome] = _useState('');
  const [regCog, setRegCog] = _useState('');
  const [regAz, setRegAz] = _useState('');
  const [regRuolo, setRegRuolo] = _useState('Tecnico');
  const [regCode, setRegCode] = _useState('');
  const [regAccept, setRegAccept] = _useState(false);

  // login as cliente
  const loginCliente = (e) => {
    e.preventDefault();
    onLogin({
      nome: 'Lamiere Padane S.p.A.',
      email: 'm.rossi@lamierepadane.it',
      ruolo: 'Cliente',
      iniziali: 'LP',
      clienteId: 'c01',
    });
  };

  const submit = (e) => {
    e.preventDefault();
    const errs = {};
    if (tab === 'login') {
      if (!email.includes('@')) errs.email = 'Email non valida';
      if (pw.length < 4) errs.pw = 'Password troppo corta';
    } else {
      if (!regNome) errs.regNome = 'Richiesto';
      if (!regCog) errs.regCog = 'Richiesto';
      if (!email.includes('@')) errs.email = 'Email non valida';
      if (pw.length < 4) errs.pw = 'Min. 8 caratteri';
      if (!regCode) errs.regCode = 'Codice di invito richiesto';
      if (!regAccept) errs.regAccept = 'Accetta i termini per procedere';
    }
    setErrors(errs);
    if (Object.keys(errs).length === 0) {
      onLogin({
        nome: tab === 'login' ? 'Marco Bianchi' : `${regNome} ${regCog}`.trim(),
        email,
        ruolo: tab === 'login' ? 'Admin' : regRuolo,
        iniziali: tab === 'login' ? 'MB' : `${(regNome[0]||'?').toUpperCase()}${(regCog[0]||'').toUpperCase()}`,
      });
    }
  };

  return (
    <div className="eb-auth">
      <aside className="eb-auth__panel">
        <div className="eb-auth__panel-top">
          <div className="eb-auth__brand">
            <span className="eb-auth__brand-mark">▣</span>
            <span className="eb-auth__brand-name">EBATCH · CONSOLE</span>
          </div>
          <h1 className="eb-auth__claim">
            Il <em>controllo remoto</em> dei tuoi impianti, in un unico cruscotto.
          </h1>
          <p className="eb-auth__claim-sub">
            Operazioni, contratti, backup, log e API verso ogni installazione EBATCH —
            tracciabilità end-to-end dal PLC fino al gestionale.
          </p>
        </div>
        <div>
          <div className="eb-auth__stats">
            <div className="eb-auth__stat">
              <div className="eb-auth__stat-n">427</div>
              <div className="eb-auth__stat-l">Impianti connessi</div>
            </div>
            <div className="eb-auth__stat">
              <div className="eb-auth__stat-n">99.7%</div>
              <div className="eb-auth__stat-l">Uptime heartbeat</div>
            </div>
            <div className="eb-auth__stat">
              <div className="eb-auth__stat-n">12.4M</div>
              <div className="eb-auth__stat-l">API calls / mese</div>
            </div>
          </div>
          <div className="eb-auth__panel-bot" style={{ marginTop: 24 }}>
            v3.4.12 · build 8842 · © 2026 Elettrondata S.r.l.
          </div>
        </div>
      </aside>

      <main className="eb-auth__form">
        <div className="eb-auth__form-inner">
          <div className="eb-auth__tabs" role="tablist">
            <button
              type="button"
              className={`eb-auth__tab ${tab === 'login' ? 'is-active' : ''}`}
              onClick={() => setTab('login')}
            >Accesso</button>
            <button
              type="button"
              className={`eb-auth__tab ${tab === 'reg' ? 'is-active' : ''}`}
              onClick={() => setTab('reg')}
            >Registrazione</button>
          </div>

          {tab === 'login' ? (
            <>
              <h2 className="eb-auth__title">Accedi alla console</h2>
              <p className="eb-auth__sub">Solo personale autorizzato Elettrondata.</p>
              <form onSubmit={submit} className="eb-auth__row">
                <Field label="Email aziendale" error={errors.email}>
                  <Input
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    placeholder="nome.cognome@elettrondata.it"
                    autoComplete="email"
                  />
                </Field>
                <Field label="Password" error={errors.pw}>
                  <div style={{ position: 'relative' }}>
                    <Input
                      type={showPw ? 'text' : 'password'}
                      value={pw}
                      onChange={(e) => setPw(e.target.value)}
                      style={{ paddingRight: 40, width: '100%' }}
                    />
                    <button
                      type="button"
                      onClick={() => setShowPw(!showPw)}
                      style={{
                        position: 'absolute', right: 6, top: 6,
                        width: 28, height: 'calc(var(--row-h) - 12px)',
                        border: 'none', background: 'transparent',
                        cursor: 'default', color: 'var(--fg-3)',
                      }}
                    >
                      <Icon name="eye" size={14}/>
                    </button>
                  </div>
                </Field>
                <div className="eb-auth__small">
                  <label className="eb-auth__check">
                    <input type="checkbox" checked={remember} onChange={(e) => setRemember(e.target.checked)} />
                    Ricordami su questo dispositivo
                  </label>
                  <a className="eb-auth__link" onClick={(e) => e.preventDefault()} href="#">Password dimenticata?</a>
                </div>
                <Btn kind="primary" type="submit" full icon={<Icon name="arrow" size={13}/>}>
                  Accedi
                </Btn>
                <div className="eb-auth__divider">oppure</div>
                <div className="eb-auth__sso">
                  <Btn kind="ghost" icon={<Icon name="lock" size={13}/>}>SSO Microsoft</Btn>
                  <Btn kind="ghost" icon={<Icon name="lock" size={13}/>}>Token YubiKey</Btn>
                </div>
                <button type="button" onClick={loginCliente} style={{
                  marginTop: 14, padding: '10px 14px', border: '1px dashed var(--line-2)',
                  background: 'var(--primary-soft)', color: 'var(--primary)',
                  borderRadius: 'var(--r-md)', cursor: 'default', fontSize: 12, fontWeight: 600,
                  textAlign: 'center',
                }}>
                  Demo · Accedi come cliente (Lamiere Padane)
                </button>
              </form>
            </>
          ) : (
            <>
              <h2 className="eb-auth__title">Crea un account</h2>
              <p className="eb-auth__sub">Necessario codice di invito ricevuto via email.</p>
              <form onSubmit={submit} className="eb-auth__row">
                <div className="eb-auth__split">
                  <Field label="Nome" error={errors.regNome}>
                    <Input value={regNome} onChange={(e) => setRegNome(e.target.value)} placeholder="Mario"/>
                  </Field>
                  <Field label="Cognome" error={errors.regCog}>
                    <Input value={regCog} onChange={(e) => setRegCog(e.target.value)} placeholder="Rossi"/>
                  </Field>
                </div>
                <Field label="Email aziendale" error={errors.email}>
                  <Input value={email} onChange={(e) => setEmail(e.target.value)} placeholder="m.rossi@elettrondata.it"/>
                </Field>
                <Field label="Azienda / Reparto">
                  <Input value={regAz} onChange={(e) => setRegAz(e.target.value)} placeholder="Elettrondata · Service"/>
                </Field>
                <Field label="Ruolo richiesto">
                  <select
                    className="eb-input"
                    value={regRuolo}
                    onChange={(e) => setRegRuolo(e.target.value)}
                  >
                    <option>Tecnico</option>
                    <option>Amministrazione</option>
                    <option>Commerciale</option>
                    <option>Viewer</option>
                  </select>
                </Field>
                <div className="eb-auth__split">
                  <Field label="Password" error={errors.pw} hint="Min. 8 caratteri, 1 maiuscola, 1 numero">
                    <Input type="password" value={pw} onChange={(e) => setPw(e.target.value)} />
                  </Field>
                  <Field label="Codice invito" error={errors.regCode}>
                    <Input value={regCode} onChange={(e) => setRegCode(e.target.value)} placeholder="EB-XXXX-XXXX"/>
                  </Field>
                </div>
                <label className="eb-auth__check" style={{ marginTop: 4 }}>
                  <input type="checkbox" checked={twoFa} onChange={(e) => setTwoFa(e.target.checked)} />
                  Abilita 2FA via app autenticatrice (consigliato)
                </label>
                <label className="eb-auth__check">
                  <input type="checkbox" checked={regAccept} onChange={(e) => setRegAccept(e.target.checked)} />
                  Accetto i termini e l'informativa privacy
                </label>
                {errors.regAccept && <span className="eb-field__err">{errors.regAccept}</span>}
                <Btn kind="primary" type="submit" full icon={<Icon name="arrow" size={13}/>}>
                  Richiedi accesso
                </Btn>
              </form>
            </>
          )}

          <div className="eb-auth__foot">
            <span>HTTPS · TLS 1.3 · ISO 27001</span>
            <span>support@elettrondata.it</span>
          </div>
        </div>
      </main>
    </div>
  );
}

window.EB_AUTH = { AuthPage };
