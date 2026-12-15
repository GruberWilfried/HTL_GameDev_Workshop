mergeInto(LibraryManager.library, {
    WorkshopUsesTouch: function () {
        var touch = /Android|iPhone|iPad|iPod/i.test(navigator.userAgent) ||
            (navigator.maxTouchPoints > 0 && window.matchMedia("(pointer: coarse)").matches);
        if (touch) {
            var canvas = Module["canvas"];
            canvas.style.touchAction = "none";
            canvas.style.overscrollBehavior = "contain";
        }
        return touch ? 1 : 0;
    }
});
