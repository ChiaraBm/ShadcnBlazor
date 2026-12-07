window.shadcnBlazor = {
    getBoundingBox: function (element) {
        if (element instanceof HTMLElement) return element.getBoundingClientRect();

        return {};
    },

    // getBoundingClientRect includes any running CSS transform, so a popup that is still
    // playing its enter animation reports a shrunk box. offsetWidth/Height are the layout
    // size, which is what positioning maths needs.
    getLayoutSize: function (element) {
        if (element instanceof HTMLElement) return {
            width: element.offsetWidth, height: element.offsetHeight
        };

        return { width: 0, height: 0 };
    },

    getViewport: function () {
        return {
            height: window.innerHeight, width: window.innerWidth
        }
    },

    getMatchMedia(query) {
        return window.matchMedia(query).matches;
    }
}