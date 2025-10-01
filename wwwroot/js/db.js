
// Minimal IndexedDB helper for CalendarWasm
window.calendarDb = (function () {
  const _withStore = (db, storeName, mode, fn) => {
    return new Promise((resolve, reject) => {
      const tx = db.transaction(storeName, mode);
      const store = tx.objectStore(storeName);
      const req = fn(store);
      req.onsuccess = () => resolve(req.result);
      req.onerror = () => reject(req.error);
    });
  };

  let _db = null;

  async function open(name, version) {
    if (_db) return true;
    _db = await new Promise((resolve, reject) => {
      const req = indexedDB.open(name, version);
      req.onupgradeneeded = (e) => {
        const db = req.result;
        if (!db.objectStoreNames.contains('categories')) {
          const s = db.createObjectStore('categories', { keyPath: 'id' });
          s.createIndex('name', 'name', { unique: false });
          s.createIndex('isActive', 'isActive', { unique: false });
        }
        if (!db.objectStoreNames.contains('attendees')) {
          const s = db.createObjectStore('attendees', { keyPath: 'id' });
          s.createIndex('name', 'name', { unique: false });
          s.createIndex('email', 'email', { unique: true });
        }
        if (!db.objectStoreNames.contains('events')) {
          const s = db.createObjectStore('events', { keyPath: 'id' });
          s.createIndex('startUtc', 'startUtc', { unique: false });
          s.createIndex('endUtc', 'endUtc', { unique: false });
          s.createIndex('categoryId', 'categoryId', { unique: false });
        }
      };
      req.onsuccess = () => resolve(req.result);
      req.onerror = () => reject(req.error);
    });
    return true;
  }

  async function get(store, id)        { return _withStore(_db, store, 'readonly',  s => s.get(id)); }
  async function getAll(store)          { return _withStore(_db, store, 'readonly',  s => s.getAll()); }
  async function add(store, entity)     { return _withStore(_db, store, 'readwrite', s => s.add(entity)); }
  async function put(store, entity)     { return _withStore(_db, store, 'readwrite', s => s.put(entity)); }
  async function remove(store, id)      { return _withStore(_db, store, 'readwrite', s => s.delete(id)); }
  async function clear(store)           { return _withStore(_db, store, 'readwrite', s => s.clear()); }

  return { open, get, getAll, add, put, delete: remove, clear };
})();
