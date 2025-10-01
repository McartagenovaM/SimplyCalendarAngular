window.calendarDb = {
    open: (name, version) => {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open(name, version);
            request.onupgradeneeded = e => {
                const db = e.target.result;
                if (!db.objectStoreNames.contains('events')) {
                    db.createObjectStore('events', { keyPath: 'id' });
                }
                if (!db.objectStoreNames.contains('categories')) {
                    db.createObjectStore('categories', { keyPath: 'id' });
                }
                if (!db.objectStoreNames.contains('attendees')) {
                    db.createObjectStore('attendees', { keyPath: 'id' });
                }
            };
            request.onsuccess = e => {
                window.db = e.target.result;
                resolve();
            };
            request.onerror = e => reject(e.target.error);
        });
    },
    get: (store, id) => {
        return new Promise((resolve, reject) => {
            const transaction = window.db.transaction(store, 'readonly');
            const objectStore = transaction.objectStore(store);
            const request = objectStore.get(id);
            request.onsuccess = e => resolve(e.target.result);
            request.onerror = e => reject(e.target.error);
        });
    },
    getAll: (store) => {
        return new Promise((resolve, reject) => {
            const transaction = window.db.transaction(store, 'readonly');
            const objectStore = transaction.objectStore(store);
            const request = objectStore.getAll();
            request.onsuccess = e => resolve(e.target.result);
            request.onerror = e => reject(e.target.error);
        });
    },
    add: (store, entity) => {
        return new Promise((resolve, reject) => {
            const transaction = window.db.transaction(store, 'readwrite');
            const objectStore = transaction.objectStore(store);
            const request = objectStore.add(entity);
            request.onsuccess = () => resolve();
            request.onerror = e => reject(e.target.error);
        });
    },
    put: (store, entity) => {
        return new Promise((resolve, reject) => {
            const transaction = window.db.transaction(store, 'readwrite');
            const objectStore = transaction.objectStore(store);
            const request = objectStore.put(entity);
            request.onsuccess = () => resolve();
            request.onerror = e => reject(e.target.error);
        });
    },
    delete: (store, id) => {
        return new Promise((resolve, reject) => {
            const transaction = window.db.transaction(store, 'readwrite');
            const objectStore = transaction.objectStore(store);
            const request = objectStore.delete(id);
            request.onsuccess = () => resolve();
            request.onerror = e => reject(e.target.error);
        });
    },
    clear: (store) => {
        return new Promise((resolve, reject) => {
            const transaction = window.db.transaction(store, 'readwrite');
            const objectStore = transaction.objectStore(store);
            const request = objectStore.clear();
            request.onsuccess = () => resolve();
            request.onerror = e => reject(e.target.error);
        });
    }
};