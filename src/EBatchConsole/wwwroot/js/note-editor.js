// ─────────────────────────────────────────────────────────────────
// Editor Tiptap per pagine personali stile Notion.
// Caricato come modulo ESM. Fornisce createEditor(elemId, opts):
//   - opts.contentJson  → ProseMirror JSON iniziale
//   - opts.onChange     → callback con json salvabile
//   - opts.onInternalLinkClick(refType, refId, url, title)
//
// Slash menu (/) e comando + apre il menu inserisci-blocco.
// Mention con # cerca riferimenti interni via /api/note/ref-search.
// ─────────────────────────────────────────────────────────────────
import { Editor } from 'https://esm.sh/@tiptap/core@2.6.6';
import StarterKit from 'https://esm.sh/@tiptap/starter-kit@2.6.6';
import Link from 'https://esm.sh/@tiptap/extension-link@2.6.6';
import Table from 'https://esm.sh/@tiptap/extension-table@2.6.6';
import TableRow from 'https://esm.sh/@tiptap/extension-table-row@2.6.6';
import TableHeader from 'https://esm.sh/@tiptap/extension-table-header@2.6.6';
import TableCell from 'https://esm.sh/@tiptap/extension-table-cell@2.6.6';
import Placeholder from 'https://esm.sh/@tiptap/extension-placeholder@2.6.6';
import Underline from 'https://esm.sh/@tiptap/extension-underline@2.6.6';

// Custom Mark "internalLink": rappresenta un link applicativo cliccabile.
// openOnClick:false → Tiptap non apre il link nativamente; lo gestiamo noi via _blazorLink.
const InternalLink = Link.extend({
  name: 'internalLink',
  addOptions() {
    return { ...this.parent?.(), openOnClick: false };
  },
  addAttributes() {
    return {
      href: { default: null },
      'data-ref-type': { default: null, parseHTML: el => el.getAttribute('data-ref-type') },
      'data-ref-id':   { default: null, parseHTML: el => el.getAttribute('data-ref-id') },
    };
  },
  renderHTML({ HTMLAttributes }) {
    return ['a', { ...HTMLAttributes, class: 'eb-tt-internal' }, 0];
  },
});

// ──────────────────────────────── slash menu ────────────────────────────────
const SLASH_ITEMS = (editor) => ([
  { id: 'h1',   icon: 'H₁',  label: 'Heading 1',     hint: '#',  run: () => editor.chain().focus().toggleHeading({level:1}).run() },
  { id: 'h2',   icon: 'H₂',  label: 'Heading 2',     hint: '##', run: () => editor.chain().focus().toggleHeading({level:2}).run() },
  { id: 'h3',   icon: 'H₃',  label: 'Heading 3',     hint: '###',run: () => editor.chain().focus().toggleHeading({level:3}).run() },
  { id: 'ul',   icon: '•',   label: 'Lista puntata', hint: '-',  run: () => editor.chain().focus().toggleBulletList().run() },
  { id: 'ol',   icon: '1.',  label: 'Lista numerata',hint: '1.', run: () => editor.chain().focus().toggleOrderedList().run() },
  { id: 'todo', icon: '☑',   label: 'Task list',     hint: '[]', run: () => editor.chain().focus().toggleTaskList?.().run() },
  { id: 'quote',icon: '❝',   label: 'Citazione',     hint: '>',  run: () => editor.chain().focus().toggleBlockquote().run() },
  { id: 'code', icon: '<>',  label: 'Codice',        hint: '`',  run: () => editor.chain().focus().toggleCodeBlock().run() },
  { id: 'rule', icon: '─',   label: 'Separatore',    hint: '---',run: () => editor.chain().focus().setHorizontalRule().run() },
  { id: 'tbl',  icon: '▦',   label: 'Tabella',       hint: '',   run: () => editor.chain().focus().insertTable({ rows: 3, cols: 3, withHeaderRow: true }).run() },
  { id: 'ref',  icon: '🔗',  label: 'Link interno…', hint: '#',  run: () => { if (window._blazorOpenRefPicker) window._blazorOpenRefPicker(); else triggerRefSearch(editor); } },
]);

let currentSlash = null;
function showSlashMenu(editor, anchorRect) {
  hideSlashMenu();
  const menu = document.createElement('div');
  menu.className = 'eb-slash';
  menu.style.left = `${anchorRect.left}px`;
  menu.style.top  = `${anchorRect.bottom + 4}px`;
  const hd = document.createElement('div');
  hd.className = 'eb-slash__hd';
  hd.textContent = 'Inserisci blocco';
  menu.appendChild(hd);
  for (const it of SLASH_ITEMS(editor)) {
    const row = document.createElement('div');
    row.className = 'eb-slash__item';
    row.innerHTML = `<span class="eb-slash__icon">${it.icon}</span><span class="eb-slash__lbl">${it.label}</span><span class="eb-slash__hint">${it.hint}</span>`;
    row.addEventListener('mousedown', e => { e.preventDefault(); it.run(); hideSlashMenu(); });
    menu.appendChild(row);
  }
  document.body.appendChild(menu);
  currentSlash = menu;
}
function hideSlashMenu() {
  if (currentSlash) { currentSlash.remove(); currentSlash = null; }
}

// ──────────────────────────────── ref search popup ────────────────────────────
let currentRef = null;
async function triggerRefSearch(editor) {
  hideSlashMenu();
  hideRefMenu();
  const sel = window.getSelection();
  if (!sel || sel.rangeCount === 0) return;
  const range = sel.getRangeAt(0).cloneRange();
  const rect = range.getBoundingClientRect();
  const menu = document.createElement('div');
  menu.className = 'eb-slash';
  menu.style.left = `${rect.left}px`;
  menu.style.top  = `${rect.bottom + 4}px`;
  const hd = document.createElement('div');
  hd.className = 'eb-slash__hd';
  hd.textContent = 'Cerca riferimento';
  menu.appendChild(hd);
  const input = document.createElement('input');
  input.style.cssText = 'width:100%;padding:8px 10px;border:none;border-bottom:1px solid var(--line);outline:none;background:transparent;color:inherit;font-size:13px';
  input.placeholder = 'cerca licenza, cliente, impianto…';
  menu.appendChild(input);
  const list = document.createElement('div');
  menu.appendChild(list);
  document.body.appendChild(menu);
  currentRef = menu;
  input.focus();

  let lastQ = '';
  let dirty = false;
  async function fetchHits(q) {
    if (q === lastQ || q.length < 1) return;
    lastQ = q;
    try {
      const r = await fetch(`/api/note/ref-search?q=${encodeURIComponent(q)}`);
      if (!r.ok) return;
      const hits = await r.json();
      list.innerHTML = '';
      hits.forEach(h => {
        const row = document.createElement('div');
        row.className = 'eb-slash__item';
        row.innerHTML = `
          <span class="eb-slash__icon">${iconForType(h.tipo)}</span>
          <span class="eb-slash__lbl"><b>${escapeHtml(h.titolo)}</b><br><small style="color:var(--fg-3)">${escapeHtml(h.sottotitolo||'')}</small></span>
          <span class="eb-slash__type">${h.tipo}</span>`;
        row.addEventListener('mousedown', e => {
          e.preventDefault();
          editor.chain().focus().setMark('internalLink', {
            href: h.url, 'data-ref-type': h.tipo, 'data-ref-id': h.id,
          }).insertContent(h.titolo).unsetMark('internalLink').run();
          hideRefMenu();
        });
        list.appendChild(row);
      });
    } catch {}
  }
  input.addEventListener('input', () => fetchHits(input.value.trim()));
  fetchHits('');
}
function hideRefMenu() {
  if (currentRef) { currentRef.remove(); currentRef = null; }
}
function iconForType(t) {
  return ({licenza:'🔑',cliente:'👥',impianto:'🏭',contratto:'📄',ordine:'🧾',ticket:'🎫',anomalia:'⚠️',careplan:'🛡️',backup:'💾',file:'📎',utente:'👤'})[t] || '🔗';
}
function escapeHtml(s) {
  return (s||'').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;','\'':'&#39;'}[c]));
}

// ──────────────────────────────── public API ────────────────────────────────
let _saveTimer = null;
async function saveNoteContent(paginaId, json) {
  try {
    await fetch(`/api/note/${paginaId}/content`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ contentJson: json }),
    });
  } catch {}
}
export function createEditor(elemId, opts) {
  const el = document.getElementById(elemId);
  if (!el) return null;
  const paginaId = opts.paginaId;

  const editor = new Editor({
    element: el,
    extensions: [
      StarterKit.configure({ heading: { levels: [1, 2, 3] } }),
      Placeholder.configure({ placeholder: 'Inizia a scrivere…' }),
      Table.configure({ resizable: false }),
      TableRow,
      TableHeader,
      TableCell,
      Underline,
      InternalLink,
    ],
    content: opts.contentJson ? safeJsonContent(opts.contentJson) : '<p></p>',
    editorProps: {
      attributes: { class: 'eb-tt' },
      handleDOMEvents: {
        keydown: (view, ev) => {
          if (ev.key === '/') {
            // Mostra slash menu sulla posizione del caret
            setTimeout(() => {
              const sel = window.getSelection();
              if (sel && sel.rangeCount) {
                const r = sel.getRangeAt(0).getBoundingClientRect();
                showSlashMenu(editor, r);
              }
            }, 0);
          } else if (ev.key === '#') {
            ev.preventDefault();
            if (window._blazorOpenRefPicker) window._blazorOpenRefPicker();
            else triggerRefSearch(editor);
          } else if (ev.key === 'Escape') {
            hideSlashMenu(); hideRefMenu();
          }
          return false;
        },
        click: (view, ev) => {
          // intercetta click su link interni → apre tab in-app via Blazor NavigationManager
          const a = ev.target.closest('a.eb-tt-internal');
          if (a) {
            ev.preventDefault();
            const url = a.getAttribute('href');
            if (opts.onInternalLink) {
              opts.onInternalLink(url, a.textContent);
            } else if (window._blazorLink) {
              window._blazorLink(url, a.textContent);
            } else {
              window.location.href = url;
            }
            return true;
          }
          return false;
        },
      },
    },
    onUpdate: ({ editor }) => {
      const json = JSON.stringify(editor.getJSON());
      // Debounce 800ms
      if (_saveTimer) clearTimeout(_saveTimer);
      _saveTimer = setTimeout(() => {
        if (paginaId) saveNoteContent(paginaId, json);
        if (opts.onSaved) opts.onSaved();
      }, 800);
    },
  });

  // Intercetta click sui link interni a livello document (capture phase, così batte
  // qualunque altro handler — Tiptap, browser nativo, ecc.). Registrato una sola volta.
  if (!window._ebInternalLinkHandlerInstalled) {
    window._ebInternalLinkHandlerInstalled = true;
    const handler = (ev) => {
      const a = ev.target.closest && ev.target.closest('a.eb-tt-internal');
      if (!a) return;
      ev.preventDefault();
      ev.stopImmediatePropagation();
      const url = a.getAttribute('href');
      if (window._blazorLink) window._blazorLink(url);
      else window.location.href = url;
    };
    // Sia mousedown (per battere il default browser/Tiptap) sia click (per Enter su anchor).
    document.addEventListener('mousedown', handler, true);
    document.addEventListener('click', handler, true);
    document.addEventListener('auxclick', handler, true); // middle-click
  }

  // Plus inline: bottone "+" in fondo all'editor che apre lo slash menu.
  const plus = document.createElement('button');
  plus.type = 'button';
  plus.textContent = '+ Aggiungi blocco';
  plus.className = 'eb-filters__btn';
  plus.style.cssText = 'margin-top:14px;font-size:11.5px';
  plus.addEventListener('mousedown', e => {
    e.preventDefault();
    editor.commands.focus();
    const r = plus.getBoundingClientRect();
    showSlashMenu(editor, { left: r.left, bottom: r.bottom });
  });
  el.parentElement?.appendChild(plus);

  document.addEventListener('click', e => {
    if (!e.target.closest('.eb-slash')) { hideSlashMenu(); hideRefMenu(); }
  });

  return editor;
}

export function setEditorContent(editor, contentJson) {
  if (!editor) return;
  editor.commands.setContent(contentJson ? safeJsonContent(contentJson) : '<p></p>');
}

export function execCommand(editor, id) {
  if (!editor) return;
  const c = editor.chain().focus();
  if (id.startsWith('heading:')) {
    const lvl = id.split(':')[1];
    if (lvl === 'p') c.setParagraph().run();
    else c.toggleHeading({ level: parseInt(lvl.replace('h','')) }).run();
    return;
  }
  switch (id) {
    case 'undo': c.undo().run(); break;
    case 'redo': c.redo().run(); break;
    case 'bold': c.toggleBold().run(); break;
    case 'italic': c.toggleItalic().run(); break;
    case 'underline': c.toggleUnderline?.().run(); break;
    case 'strike': c.toggleStrike().run(); break;
    case 'code': c.toggleCode().run(); break;
    case 'codeBlock': c.toggleCodeBlock().run(); break;
    case 'bulletList': c.toggleBulletList().run(); break;
    case 'orderedList': c.toggleOrderedList().run(); break;
    case 'blockquote': c.toggleBlockquote().run(); break;
    case 'insertTable': c.insertTable({ rows: 3, cols: 3, withHeaderRow: true }).run(); break;
    case 'addRowAfter': c.addRowAfter().run(); break;
    case 'addRowBefore': c.addRowBefore().run(); break;
    case 'deleteRow': c.deleteRow().run(); break;
    case 'addColumnAfter': c.addColumnAfter().run(); break;
    case 'addColumnBefore': c.addColumnBefore().run(); break;
    case 'deleteColumn': c.deleteColumn().run(); break;
    case 'deleteTable': c.deleteTable().run(); break;
    case 'hr': c.setHorizontalRule().run(); break;
    default: break;
  }
}

export function insertExternalLink(editor, url, text) {
  if (!editor) return;
  const c = editor.chain().focus();
  if (text && text.length > 0) {
    c.insertContent(`<a href="${escapeAttr(url)}" target="_blank" rel="noopener">${escapeHtml(text)}</a>`).run();
  } else {
    // Aggiungi attributo come Mark Link standard sul testo selezionato.
    c.extendMarkRange('link').setLink({ href: url, target: '_blank' }).run();
  }
}

export function insertInternalLink(editor, url, refType, refId, title) {
  if (!editor) return;
  const html = `<a class="eb-tt-internal" href="${escapeAttr(url)}" data-ref-type="${escapeAttr(refType)}" data-ref-id="${escapeAttr(refId)}">${escapeHtml(title)}</a>&nbsp;`;
  editor.chain().focus().insertContent(html).run();
}

function escapeAttr(s) { return (s||'').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;','\'':'&#39;'}[c])); }

export function destroyEditor(editor) {
  hideSlashMenu(); hideRefMenu();
  if (editor) editor.destroy();
}

function safeJsonContent(s) {
  try { return JSON.parse(s); } catch { return '<p></p>'; }
}
