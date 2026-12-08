window.NovaStore = (function () {
  const KEY = "novashop_tracker_todos_v4";

  function load() {
    try {
      const raw = localStorage.getItem(KEY);
      if (raw) {
        const parsed = JSON.parse(raw);
        if (Array.isArray(parsed)) return parsed;
      }
    } catch (_) {}
    return NOVA_DATA.defaultTodos.map(t => ({ ...t }));
  }

  let todos = load();
  const listeners = [];

  function save() {
    try { localStorage.setItem(KEY, JSON.stringify(todos)); } catch (_) {}
    listeners.forEach(fn => fn());
  }

  return {
    subscribe(fn) { listeners.push(fn); },
    getTodos() { return todos; },
    toggle(id) {
      todos = todos.map(t => t.id === id ? { ...t, done: !t.done } : t);
      save();
    },
    add(text, owner) {
      const clean = text.trim();
      if (!clean) return;
      todos = [{ id: "t" + Date.now(), text: clean, owner: owner || "Khoa", done: false }, ...todos];
      save();
    },
    remove(id) {
      todos = todos.filter(t => t.id !== id);
      save();
    },
    reset() {
      todos = NOVA_DATA.defaultTodos.map(t => ({ ...t }));
      save();
    },
    stats() {
      const total = todos.length;
      const done = todos.filter(t => t.done).length;
      const pct = total ? Math.round((done / total) * 100) : 0;
      return { total, done, left: total - done, pct };
    },
    memberStats(memberId) {
      const list = todos.filter(t => t.owner === memberId);
      const done = list.filter(t => t.done).length;
      const pct = list.length ? Math.round((done / list.length) * 100) : 0;
      return { total: list.length, done, pct };
    }
  };
})();
