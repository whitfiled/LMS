/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

import assert from "node:assert/strict";
import test from "node:test";
import { applyBrandingColors } from "../wwwroot/js/branding.js";

test("applies resolved colors under their original branding names", () => {
  const applied = new Map();
  globalThis.CSS = { supports: (_, value) => /^#[0-9a-f]{6}$/i.test(value) };
  globalThis.document = { documentElement: { style: { setProperty: (name, value) => applied.set(name, value) } } };

  applyBrandingColors({ "primary-color": "#123456", "link-color": "#654321", "login-content-border-color": "none" });

  assert.equal(applied.get("--primary-color"), "#123456");
  assert.equal(applied.get("--link-color"), "#654321");
  assert.equal(applied.get("--login-content-border-color"), "none");
});

test("rejects unsafe values before changing any properties", () => {
  const applied = [];
  globalThis.CSS = { supports: (_, value) => /^#[0-9a-f]{6}$/i.test(value) };
  globalThis.document = { documentElement: { style: { setProperty: (...args) => applied.push(args) } } };

  assert.throws(() => applyBrandingColors({ "primary-color": "#123456", "link-color": "red; background: url(https://example.com)" }));
  assert.deepEqual(applied, []);
});

test("rejects invalid property names", () => {
  globalThis.CSS = { supports: () => true };
  assert.throws(() => applyBrandingColors({ "color; display": "red" }));
});
