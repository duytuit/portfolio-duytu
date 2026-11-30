document.addEventListener("click", async event => {
    const button = event.target.closest("[data-copy-caption]");
    if (!button) return;
    const caption = document.getElementById(button.dataset.copyCaption);
    if (!caption) return;
    try {
        await navigator.clipboard.writeText(caption.value);
        button.textContent = "Đã copy";
    } catch {
        caption.select();
        caption.focus();
    }
});
