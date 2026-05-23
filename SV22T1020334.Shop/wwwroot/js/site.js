// "Quay lại" thông minh: theo lịch sử tab (history.back), hoặc referrer cùng site (vd. mở tab mới),
// cuối cùng mới dùng href do server render (dự phòng an toàn).
(function () {
    function sameShopOrigin(url) {
        try {
            return new URL(url, window.location.href).origin === window.location.origin;
        } catch (e) {
            return false;
        }
    }

    document.addEventListener(
        "click",
        function (e) {
            var a = e.target.closest("a.shop-back-link--smart");
            if (!a) return;
            var href = a.getAttribute("href");
            if (!href || href === "#") return;

            e.preventDefault();

            if (window.history.length > 1) {
                window.history.back();
                return;
            }

            var ref = document.referrer;
            if (ref && sameShopOrigin(ref)) {
                window.location.assign(ref);
                return;
            }

            window.location.href = a.href;
        },
        false
    );
})();