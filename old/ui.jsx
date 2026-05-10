// ui.jsx — componenti base condivisi (mono-outline, B2B industrial)

const { useState, useEffect, useRef, useMemo, useCallback } = React;

// ───────── primitivi ─────────
function Dot({ status = 'ok', onClick, title, size = 8, ring = false }) {
  // status: ok | err | warn | mute
  const colors = {
    ok:   { fg: 'var(--ok)',   bg: 'var(--ok)' },
    err:  { fg: 'var(--err)',  bg: 'var(--err)' },
    warn: { fg: 'var(--warn)', bg: 'var(--warn)' },
    mute: { fg: 'var(--mute)', bg: '#fff' },
  };
  const c = colors[status] || colors.mute;
  return (
    <button
      type="button"
      onClick={onClick}
      title={title}
      className={`eb-dot ${onClick ? 'eb-dot--click' : ''} ${ring ? 'eb-dot--ring' : ''}`}
      style={{ width: size, height: size, background: c.bg }}
      aria-label={title || 'indicator'}
    />
  );
}

function Tag({ children, kind = 'default' }) {
  return <span className={`eb-tag eb-tag--${kind}`}>{children}</span>;
}

function Btn({ children, kind = 'default', onClick, disabled, type = 'button', icon, full }) {
  return (
    <button
      type={type}
      onClick={onClick}
      disabled={disabled}
      className={`eb-btn eb-btn--${kind} ${full ? 'eb-btn--full' : ''}`}
    >
      {icon && <span className="eb-btn__i">{icon}</span>}
      <span>{children}</span>
    </button>
  );
}

function Field({ label, children, hint, error }) {
  return (
    <label className="eb-field">
      <span className="eb-field__lbl">{label}</span>
      {children}
      {hint && !error && <span className="eb-field__hint">{hint}</span>}
      {error && <span className="eb-field__err">{error}</span>}
    </label>
  );
}

function Input(props) {
  return <input {...props} className={`eb-input ${props.className || ''}`} />;
}

// ───────── icona inline minimale ─────────
function Icon({ name, size = 14 }) {
  const s = size;
  const stroke = { stroke: 'currentColor', strokeWidth: 1.4, fill: 'none', strokeLinecap: 'square', strokeLinejoin: 'miter' };
  switch (name) {
    case 'users':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><circle cx="6" cy="5" r="2.2"/><path d="M2 14c.5-2.5 2-3.5 4-3.5s3.5 1 4 3.5"/><circle cx="11.5" cy="5.5" r="1.7"/><path d="M9.5 10.7c.3-.1.6-.2 1-.2 1.7 0 2.7 1 3 2.5"/></svg>;
    case 'plant':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M2 14V7l4 2V7l4 2V4l4 2v8z"/><path d="M2 14h12"/></svg>;
    case 'logs':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M3 2h7l3 3v9H3z"/><path d="M5 7h6M5 9.5h6M5 12h4"/></svg>;
    case 'dash':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><rect x="2" y="2" width="5" height="6"/><rect x="9" y="2" width="5" height="3"/><rect x="9" y="7" width="5" height="7"/><rect x="2" y="10" width="5" height="4"/></svg>;
    case 'x':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M3 3l10 10M13 3L3 13"/></svg>;
    case 'chev':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M5 3l5 5-5 5"/></svg>;
    case 'arrow':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M3 8h10M9 4l4 4-4 4"/></svg>;
    case 'plus':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M8 3v10M3 8h10"/></svg>;
    case 'send':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M2 8L14 2l-3 12-3-5z"/></svg>;
    case 'upload':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M2 11v3h12v-3M8 2v9M5 5l3-3 3 3"/></svg>;
    case 'history':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><circle cx="8" cy="8" r="6"/><path d="M8 5v3l2 1.5"/></svg>;
    case 'search':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><circle cx="7" cy="7" r="4.5"/><path d="M10.5 10.5L14 14"/></svg>;
    case 'download':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M2 11v3h12v-3M8 11V2M5 8l3 3 3-3"/></svg>;
    case 'lock':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><rect x="3" y="7" width="10" height="7"/><path d="M5 7V5a3 3 0 016 0v2"/></svg>;
    case 'eye':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M1.5 8s2.5-5 6.5-5 6.5 5 6.5 5-2.5 5-6.5 5S1.5 8 1.5 8z"/><circle cx="8" cy="8" r="2"/></svg>;
    case 'pdf':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M3 2h7l3 3v9H3z"/><text x="4.5" y="12" fontSize="3.6" fontFamily="monospace" stroke="none" fill="currentColor">PDF</text></svg>;
    case 'file':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M3 2h7l3 3v9H3z"/></svg>;
    case 'check':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><path d="M3 8.5L6.5 12 13 4.5"/></svg>;
    case 'mail':
      return <svg width={s} height={s} viewBox="0 0 16 16" {...stroke}><rect x="2" y="3" width="12" height="10"/><path d="M2 4l6 5 6-5"/></svg>;
    default: return null;
  }
}

// ───────── overlay shell ─────────
function Overlay({ open, onClose, children, size = 'md', side, title, subtitle, actions }) {
  // size: sm | md | lg | full ; side: undefined | 'right' | 'left' | 'center'(default)
  useEffect(() => {
    if (!open) return;
    const onKey = (e) => { if (e.key === 'Escape') onClose && onClose(); };
    document.addEventListener('keydown', onKey);
    return () => document.removeEventListener('keydown', onKey);
  }, [open, onClose]);
  if (!open) return null;
  const cls = `eb-ov eb-ov--${size} ${side ? `eb-ov--${side}` : 'eb-ov--center'}`;
  return (
    <div className="eb-ov-bg" onMouseDown={(e) => e.target === e.currentTarget && onClose && onClose()}>
      <div className={cls} role="dialog">
        {(title || onClose) && (
          <header className="eb-ov__hd">
            <div className="eb-ov__hd-l">
              {title && <h3>{title}</h3>}
              {subtitle && <p>{subtitle}</p>}
            </div>
            <div className="eb-ov__hd-r">
              {actions}
              {onClose && (
                <button className="eb-ov__x" onClick={onClose} aria-label="Chiudi">
                  <Icon name="x" size={14}/>
                </button>
              )}
            </div>
          </header>
        )}
        <div className="eb-ov__body">{children}</div>
      </div>
    </div>
  );
}

// ───────── topbar globale ─────────
function TopBar({ utente, page, onNav, onLogout, onKpiCustomize }) {
  const isCliente = utente?.ruolo === 'Cliente';
  const items = isCliente ? [
    { id: 'cliente',   lbl: 'Il mio account', icon: 'dash' },
  ] : [
    { id: 'dashboard',  lbl: 'Dashboard', icon: 'dash' },
    { id: 'operations', lbl: 'Operations', icon: 'history' },
    { id: 'utenti',     lbl: 'Utenti & Permessi', icon: 'users' },
    { id: 'log',        lbl: 'Log', icon: 'logs' },
  ];
  return (
    <header className="eb-top">
      <div className="eb-top__brand">
        <div className="eb-logo">
          <span className="eb-logo__mark">▣</span>
          <span className="eb-logo__txt">EBATCH</span>
          <span className="eb-logo__sub">Console · Elettrondata</span>
        </div>
      </div>
      <nav className="eb-top__nav">
        {items.map(it => (
          <button
            key={it.id}
            className={`eb-top__navbtn ${page === it.id ? 'is-active' : ''}`}
            onClick={() => onNav(it.id)}
          >
            <Icon name={it.icon} size={13}/>
            <span>{it.lbl}</span>
          </button>
        ))}
      </nav>
      <div className="eb-top__right">
        {!isCliente && page === 'dashboard' && onKpiCustomize && (
          <button className="eb-top__kpi" onClick={onKpiCustomize} title="Personalizza KPI">
            <Icon name="dash" size={12}/>
            <span>Personalizza KPI</span>
          </button>
        )}
        <div className="eb-top__env">
          <span className="eb-top__env-dot"/>
          <span>{isCliente ? `customer.elettrondata.it · ${utente.email}` : 'API · prod.elettrondata.it'}</span>
        </div>
        <div className="eb-top__user">
          <div className="eb-top__avatar">{utente?.iniziali || 'MB'}</div>
          <div className="eb-top__userMeta">
            <strong>{utente?.nome || 'Marco Bianchi'}</strong>
            <span>{utente?.ruolo || 'Admin'}</span>
          </div>
          <button className="eb-top__logout" onClick={onLogout} title="Esci">
            <Icon name="x" size={12}/>
          </button>
        </div>
      </div>
    </header>
  );
}

window.EB_UI = { Dot, Tag, Btn, Field, Input, Icon, Overlay, TopBar };
