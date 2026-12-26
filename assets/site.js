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
  // Enlarge same-origin screenshots without leaving the page. A native
  // dialog traps focus, supports Escape, and returns focus to the opener.
  const dialog = document.getElementById("screen-dialog");
  if (dialog && typeof dialog.showModal === "function") {
    const body = dialog.querySelector(".screen-dialog-body");
    const caption = document.getElementById("screen-dialog-caption");
    const close = dialog.querySelector(".screen-close");
    document.querySelectorAll(".screen-open").forEach(button => {
      button.disabled = false;
      button.addEventListener("click", () => {
        const original = button.querySelector("img");
        const enlarged = new Image();
        enlarged.src = original.getAttribute("src");
        enlarged.alt = original.alt;
        caption.textContent = original.alt;
        body.replaceChildren(enlarged);
        dialog.showModal();
        close.focus();
      });
    });
    close.addEventListener("click", () => dialog.close());
    // Backdrop clicks dismiss; clicks on the enlarged image do not.
    dialog.addEventListener("click", event => {
      if (event.target === dialog) dialog.close();
    });
    dialog.addEventListener("close", () => body.replaceChildren());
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
