/* Progressive enhancement: the static pages and official links work without JS. */
(() => {
  "use strict";
  const copy = document.getElementById("copy-hash");
  const hash = document.getElementById("zip-hash");
  const status = document.getElementById("copy-status");
  // Only expose clipboard control where supported. The hash remains selectable.
  if (copy && hash && status && navigator.clipboard) {
    copy.hidden = false;
    copy.addEventListener("click", async () => {
      try {
        await navigator.clipboard.writeText(hash.textContent.trim());
        status.textContent = copy.dataset.copied;
      } catch {
        status.textContent = copy.dataset.fail;
      }
    });
  }
  // Request the public screenshot only after an explicit visitor action.
  // This avoids silently making requests to a third-party host.
  const button = document.getElementById("load-screen");
  const stage = document.getElementById("screen-stage");
  if (button && stage) {
    button.hidden = false;
    button.addEventListener("click", () => {
      const screenshot = new Image();
      screenshot.alt = button.dataset.alt;
      screenshot.referrerPolicy = "no-referrer";
      screenshot.decoding = "async";
      button.disabled = true;
      screenshot.addEventListener("load", () => {
        stage.replaceChildren(screenshot);
        button.remove();
      }, {once: true});
      screenshot.addEventListener("error", () => {
        button.disabled = false;
      }, {once: true});
      screenshot.src = button.dataset.src;
    });
  }
  // Close the native language popover when Escape is pressed.
  const picker = document.querySelector(".locale-picker");
  if (picker) document.addEventListener("keydown", event => {
    if (event.key === "Escape" && picker.open) {
      picker.open = false;
      picker.querySelector("summary").focus();
    }
  });
})();
