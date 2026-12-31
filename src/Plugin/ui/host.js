// Talks to the plugin. Every call is answered, in order, by HostApi.cs.
const waiting = new Map();
const listeners = new Map();
// Doesn't start at 0, because answers meant for a page that failed can still arrive
let lastId = Date.now();

chrome.webview.addEventListener('message', ({ data }) => {
  if (data.event) {
    listeners.get(data.event)?.(data.data);
    return;
  }
  const { resolve, reject } = waiting.get(data.id) ?? {};
  waiting.delete(data.id);
  if (data.error !== undefined) reject?.(new Error(data.error));
  else resolve?.(data.result);
});

export function call(method, params = {}) {
  const id = ++lastId;
  return new Promise((resolve, reject) => {
    waiting.set(id, { resolve, reject });
    chrome.webview.postMessage({ id, method, params });
  });
}

export function on(event, listener) {
  listeners.set(event, listener);
}
