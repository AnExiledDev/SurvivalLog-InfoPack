// A fake root page for page.js's own tooltip on other mods' tagged rows: elements with a box, the cursor, timers and a
// clock the tests move, the bridge the page sends its messages on, and a fake Exiled's Toolkit that sizes panels.
var window = this;
var now = 100000;
Date.now = function () { return now; };

// The own tooltip's box at zoom 1; every other element has none unless a test gives it one.
var TIP_WIDTH = 200;
var TIP_HEIGHT = 60;

var timers = [];
var nextTimer = 1;
var polls = [];

function setTimeout(fn, ms) {
  var id = nextTimer++;

  timers.push({ id: id, at: now + (ms || 0), fn: fn });

  return id;
}

function clearTimeout(id) {
  timers = timers.filter(function (t) { return t.id !== id; });
}

function setInterval(fn) {
  polls.push(fn);

  return 0;
}

// Moves the clock and runs the timers that came due.
function wait(ms) {
  now += ms;

  var due = timers.filter(function (t) { return t.at <= now; });

  timers = timers.filter(function (t) { return t.at > now; });
  due.forEach(function (t) { t.fn(); });
}

function poll() {
  polls.forEach(function (fn) { fn(); });
}

// The browser's MutationObserver: a change to a watched element, or to anything inside it, waits on the watcher's queue
// until deliver() hands it over.
var watchers = [];

class MutationObserver {
  constructor(callback) {
    this.callback = callback;
    this.targets = [];
    this.records = [];
    watchers.push(this);
  }

  observe(target) { this.targets.push(target); }

  takeRecords() { return this.records.splice(0); }
}

// attribute names the attribute that changed; without one the change is to the content.
function mutated(el, attribute) {
  for (var node = el; node; node = node.parentNode) {
    watchers.forEach(function (w) { if (w.targets.indexOf(node) >= 0) w.records.push({ target: el, addedNodes: [], attributeName: attribute || null }); });
  }
}

// Hands waiting changes to their watchers until none are left, as the browser does before it draws or does anything
// else. False when they were still coming after 200 rounds, which in the game is a frozen page.
function deliver() {
  for (var round = 0; round < 200; round++) {
    var due = watchers.filter(function (w) { return w.records.length; });

    if (!due.length) return true;

    due.forEach(function (w) { w.callback(w.takeRecords(), w); });
  }

  return false;
}

// Callbacks waiting for the next frame of a game page.
var frameQueue = [];

// The callbacks run in the order they were asked for, and changes are handed over after each one.
function nextFrame() {
  frameQueue.splice(0).forEach(function (fn) {
    fn();
    deliver();
  });

  return deliver();
}

class FakeEl {
  constructor(tag) {
    var el = this;

    this.tagName = String(tag).toUpperCase();
    this.nodeType = 1;
    this.children = [];
    this.parentNode = null;
    this.style = {};
    this.attributes = {};
    this.className = '';
    this.id = '';
    this.text = '';
    this.classList = {
      add: function (name) { if (!el.classList.contains(name)) el.className = (el.className + ' ' + name).trim(); },
      remove: function (name) { el.className = el.className.split(' ').filter(function (c) { return c !== name; }).join(' '); },
      toggle: function (name, on) { if (on) el.classList.add(name); else el.classList.remove(name); },
      contains: function (name) { return el.className.split(' ').indexOf(name) >= 0; }
    };
  }

  // Setting an element's text throws out what was in it. Reading it back gives only its own text, not its children's.
  get textContent() { return this.text; }

  set textContent(value) {
    this.children.slice().forEach(function (child) { child.remove(); });
    this.text = String(value);
    mutated(this);
  }

  get lastElementChild() { return this.children[this.children.length - 1] || null; }

  get isConnected() {
    for (var node = this; node; node = node.parentNode) {
      if (node === document) return true;
    }

    return false;
  }

  appendChild(child) {
    if (child.parentNode) child.remove();
    child.parentNode = this;
    this.children.push(child);
    mutated(this);

    return child;
  }

  remove() {
    var parent = this.parentNode;

    if (!parent) return;

    parent.children.splice(parent.children.indexOf(this), 1);
    this.parentNode = null;
    mutated(parent);
  }

  after(node) {
    var parent = this.parentNode;

    if (node.parentNode) node.remove();
    node.parentNode = parent;
    parent.children.splice(parent.children.indexOf(this) + 1, 0, node);
  }

  getAttribute(name) {
    return Object.prototype.hasOwnProperty.call(this.attributes, name) ? this.attributes[name] : null;
  }

  setAttribute(name, value) {
    this.attributes[name] = String(value);
  }

  // Only the attribute lists page.js asks for, like "[data-slip-item],[data-slip-tip]".
  closest(selector) {
    var names = selector.split(',').map(function (part) { return part.trim().replace(/^\[|\]$/g, ''); });

    for (var node = this; node && node.nodeType === 1; node = node.parentNode) {
      var found = node;

      if (names.some(function (name) { return found.getAttribute(name) !== null; })) return node;
    }

    return null;
  }

  querySelector() { return null; }

  querySelectorAll() { return []; }

  addEventListener() {}

  // Drawn at its own size times its zoom and every parent's, the way the browser draws CSS zoom.
  getBoundingClientRect() {
    var zoom = 1;

    for (var node = this; node && node.nodeType === 1; node = node.parentNode) zoom *= Number(node.style.zoom) || 1;

    var isTip = this.className === 'slip-own-tip';

    return { left: 0, top: 0, width: (isTip ? TIP_WIDTH : 0) * zoom, height: (isTip ? TIP_HEIGHT : 0) * zoom };
  }
}

function findById(node, id) {
  if (node.id === id) return node;

  for (var i = 0; i < node.children.length; i++) {
    var found = findById(node.children[i], id);

    if (found) return found;
  }

  return null;
}

// The game's pages, as the iframes in this page. The root page creates a frame, then sets its src; until the page
// loads, the frame holds an empty about:blank document. A loaded Vue page has #app, and its app mounts on it later.
var frames = [];

function pageDoc(url) {
  var app = url === 'about:blank' ? null : new FakeEl('div');

  if (app) app.id = 'app';

  return {
    URL: url,
    readyState: 'complete',
    app: app,
    stateReads: 0,
    listeners: {},
    getElementById: function (id) { return id === 'app' ? app : null; },
    getElementsByClassName: function () { return []; },
    querySelector: function () { return null; },
    querySelectorAll: function () { return []; },
    addEventListener: function (type, fn) { (this.listeners[type] = this.listeners[type] || []).push(fn); }
  };
}

function gameFrame(src, url) {
  var win = {
    addEventListener: function () {},
    MutationObserver: MutationObserver,
    innerWidth: 1920,
    innerHeight: 1080,
    getComputedStyle: window.getComputedStyle,
    requestAnimationFrame: function (fn) { frameQueue.push(fn); }
  };
  var frame = { src: src, contentWindow: win, contentDocument: pageDoc(url), style: { display: 'block' } };

  frame.contentDocument.defaultView = win;

  frames.push(frame);

  return frame;
}

// The app mounting on #app, with a state that counts how often the page reads it.
function mountApp(frame) {
  var doc = frame.contentDocument;
  var state = { get visibleSides() { doc.stateReads++; return []; }, getBag: function () { return null; } };

  doc.app._vnode = { component: { setupState: state } };
}

function pollFor(ms) {
  for (var t = 0; t < ms; t += 250) {
    poll();
    wait(250);
  }
}

function diags() {
  return sent.filter(function (m) { return m.indexOf('|diag|') >= 0; });
}

var under = null;
var document = {
  nodeType: 9,
  readyState: 'complete',
  listeners: {},
  createElement: function (tag) { return new FakeEl(tag); },
  createTextNode: function (text) { var node = new FakeEl('#text'); node.nodeType = 3; node.textContent = String(text); return node; },
  getElementById: function (id) { return findById(this.head, id) || findById(this.body, id); },
  getElementsByTagName: function (tag) { return tag === 'iframe' ? frames : []; },
  querySelectorAll: function () { return []; },
  addEventListener: function (type, fn) { (this.listeners[type] = this.listeners[type] || []).push(fn); },
  elementFromPoint: function () { return under; }
};

document.head = new FakeEl('head');
document.head.parentNode = document;
document.body = new FakeEl('body');
document.body.parentNode = document;
window.innerWidth = 1920;
window.innerHeight = 1080;
window.getComputedStyle = function (el) { return { zoom: el.style.zoom || '1' }; };
window.addEventListener = function () {};

// The game's bridge to the plugin: every message the page sends, in order.
var sent = [];
window.vuplex = { postMessage: function (message) { sent.push(String(message)); } };

function readyCount() {
  return sent.filter(function (m) { return m === 'slmod|infopack|ready'; }).length;
}

function slipStyles() {
  return document.head.children.filter(function (el) { return el.id === 'slip-style'; });
}

// The cursor arriving on target at x, y.
function hover(target, x, y) {
  var e = { target: target, clientX: x, clientY: y, relatedTarget: null };

  under = target;
  (document.listeners.mouseover || []).forEach(function (fn) { fn(e); });
  (document.listeners.mousemove || []).forEach(function (fn) { fn(e); });
}

// A panel another mod draws in this page, and a tagged row in it (or on the body).
function panel() {
  return document.body.appendChild(new FakeEl('div'));
}

function tagged(words, parent) {
  var row = new FakeEl('div');

  row.setAttribute('data-slip-tip', words);

  return (parent || document.body).appendChild(row);
}

// The Toolkit as the mods see it: zoomAt multiplies the zooms it wrote on the element and the ones around it, and
// leaves out a zoom the page set itself.
window.ExiledUi = {
  version: 1,
  size: function () {},
  zoomAt: function (el) {
    var zoom = 1;

    for (var node = el; node && node.style; node = node.parentNode) {
      if (node.__toolkitZoom) zoom *= node.__toolkitZoom;
    }

    return zoom;
  }
};

function sized(el, zoom) {
  el.__toolkitZoom = zoom;
  el.style.zoom = String(zoom);
}

function ownTip() {
  return document.getElementById('slip-own-tip');
}

// The backpack page with its app mounted and the game's item tooltip in it. tip.reads counts how often the tooltip
// was redrawn, since each redraw reads the hovered item once.
function backpackTip(url) {
  var frame = gameFrame(url, url);
  var doc = frame.contentDocument;
  var tip = new FakeEl('div');
  var name = tip.appendChild(new FakeEl('div'));
  var hovered = { visible: true, item: null };

  tip.className = 'tooltip';
  tip.reads = 0;
  tip.parentNode = document.body;
  name.className = 'tooltip-name';
  doc.createElement = document.createElement;
  doc.createTextNode = document.createTextNode;
  doc.querySelector = function (selector) { return selector === '.tooltip > .tooltip-name' ? name : null; };
  mountApp(frame);
  Object.defineProperty(doc.app._vnode.component.setupState, 'tooltipState', { get: function () { tip.reads++; return hovered; } });
  tip.show = function (configId) {
    hovered.item = { cfgId: configId };
    mutated(tip);
  };

  return tip;
}

// The cursor moving over a game page.
function moveCursor(frame, x, y) {
  frame.contentDocument.listeners.mousemove.forEach(function (fn) { fn({ clientX: x, clientY: y }); });
}

// The backpack page with its tooltip up, a box for it, and counts of how often it was measured. tip.move is the game
// putting the tooltip somewhere else.
function measuredTip(url) {
  var tip = backpackTip(url);

  tip.frame = frames[frames.length - 1];
  tip.measures = 0;
  tip.size = { width: 200, height: 300 };
  tip.getBoundingClientRect = function () {
    tip.measures++;

    return { left: 0, top: 0, width: tip.size.width, height: tip.size.height };
  };
  tip.move = function (x, y) {
    moveCursor(tip.frame, x, y);
    tip.style.left = (x + 15) + 'px';
    tip.style.top = (y + 15) + 'px';
    mutated(tip, 'style');
  };

  return tip;
}

// The backpack page with one bag of items, a cell for each. grid.searches counts how often the marks were gone over.
function bagGrid(url, configIds) {
  var frame = gameFrame(url, url);
  var doc = frame.contentDocument;
  var grid = new FakeEl('div');
  var bag = { items: [] };

  grid.searches = 0;
  grid.querySelectorAll = function () { grid.searches++; return grid.children.slice(); };
  grid.cell = function () { return grid.appendChild(new FakeEl('div')); };
  grid.put = function (ids) { bag.items = ids.map(function (id) { return { cfgId: id, shelfLifeDays: -1 }; }); };
  grid.marks = function () { return grid.children.map(function (cell) { return cell.children.length; }).join(','); };
  grid.frame = frame;
  configIds.forEach(grid.cell);
  grid.put(configIds);
  doc.createElement = document.createElement;
  doc.getElementsByClassName = function () { return [grid]; };
  doc.app._vnode = { component: { setupState: { visibleSides: ['A'], getBag: function () { return bag; } } } };

  return grid;
}

// Another script that also wants its line last in the tooltip, and puts it back whenever something lands after it.
function rivalLine(tip) {
  var line = new FakeEl('div');
  var keepLast = function () { if (tip.lastElementChild !== line) tip.appendChild(line); };

  new MutationObserver(keepLast).observe(tip);
  keepLast();
}

function textOf(el) {
  return el.textContent + el.children.map(textOf).join('');
}
