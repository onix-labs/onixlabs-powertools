// The few things the tools need from the browser that .NET can't reach directly. Each is called from C# through JS interop.
window.onixlabs = {
    // The theme the page is showing: 'light' or 'dark'.
    getTheme: function () {
        return document.documentElement.getAttribute('data-theme') === 'light' ? 'light' : 'dark';
    },

    // Shows the page in the given theme and remembers it for this browser session, as the main site does.
    setTheme: function (theme) {
        document.documentElement.setAttribute('data-theme', theme);
        try { sessionStorage.setItem('theme-preference', theme); } catch (error) { /* Private browsing can refuse storage; the theme still applies. */ }
    },

    // Copies text to the clipboard; resolves to whether it worked.
    copyText: async function (text) {
        try {
            await navigator.clipboard.writeText(text);
            return true;
        } catch (error) {
            return false;
        }
    },

    // Types text into a field where its cursor is (or at the end, if it doesn't have focus), as a calculator key does, and tells .NET.
    insertText: function (element, text) {
        var hasFocus = document.activeElement === element;
        var start = hasFocus ? element.selectionStart : element.value.length;
        var end = hasFocus ? element.selectionEnd : element.value.length;
        element.value = element.value.slice(0, start) + text + element.value.slice(end);
        element.setSelectionRange(start + text.length, start + text.length);
        element.dispatchEvent(new Event('input', { bubbles: true }));
    },

    // Deletes the selection, or the character before the cursor (or the last one, without focus), as a calculator's DEL key does.
    deleteBackward: function (element) {
        var hasFocus = document.activeElement === element;
        var end = hasFocus ? element.selectionEnd : element.value.length;
        var start = hasFocus && element.selectionStart !== end ? element.selectionStart : Math.max(0, end - 1);
        element.value = element.value.slice(0, start) + element.value.slice(end);
        element.setSelectionRange(start, start);
        element.dispatchEvent(new Event('input', { bubbles: true }));
    },

    // Stops keys pressed in an element doing their usual thing (scrolling, the browser's shortcuts), so they can be inspected, except Tab,
    // which still moves the focus on, so a keyboard user is never trapped.
    captureKeys: function (element) {
        element.addEventListener('keydown', function (event) {
            if (event.key !== 'Tab') event.preventDefault();
        });
    },

    // Closes the mobile menu once a link in it has been followed.
    closePopover: function (id) {
        var element = document.getElementById(id);
        if (element && element.matches(':popover-open')) element.hidePopover();
    }
};
