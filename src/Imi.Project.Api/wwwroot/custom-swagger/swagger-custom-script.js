(function () {
    window.addEventListener("load", function () {
        setTimeout(function () {
            var logo = document.getElementsByClassName('link');
            logo[0].href = "https://swagger.io/tools/swagger-ui/";
            logo[0].target = "_blank";
            logo[0].children[0].alt = "Implemeting Swagger";
            logo[0].children[0].src = "https://www.pngall.com/wp-content/uploads/2016/03/Book-PNG-3.png";
        });
    });
})();