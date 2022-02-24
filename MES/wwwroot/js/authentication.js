const sendButton = $('#ticket-send-btn'),
    roomId = $('#room-id').val(),
    url = window.location.href,
    pathName = window.location.pathname;

function notify(msg, type) {
    toastr.options = {
        "closeButton": true,
        "progressBar": true,
        "timeOut": "8000",
        "positionClass": "toast-bottom-right"
    }
    if (type == 'error') {
        toastr.error(msg);
    } else {
        toastr.success(msg);
    }
}

$(document).ready(function () {
    if ($(".custom-select").length > 0) {
        $(".custom-select").select2({
            width: "100%",
        });
    }

    //$(".hb-input").each(function () {
    //    if ($(this).val() == "") {
    //        /*$(this).next().removeClass("active");*/
    //        $(this).parent().find(".label-hb-input").removeClass("active");
    //    } else {
    //        /*$(this).next().addClass("active");*/
    //        $(this).parent().find(".label-hb-input").addClass("active");
    //    }
    //});
});

$("body").click(function (evt) {
    if (evt.target.class == "hb-input") return;

    if ($(evt.target).closest(".hb-input").length) return;

    $(".focus-hb-input").removeClass("active");

    //$.each($(".hb-input"), function () {
    //    if ($(this).val() == "") {
    //        $(this).parent().find(".label-hb-input").removeClass("active");
    //    }
    //});
});

$(".hb-input").on("click", function () {
    $(".focus-hb-input").removeClass("active");
    //$.each($(".hb-input"), function () {
    //    if ($(this).val() == "") {
    //        $(this).parent().find(".label-hb-input").removeClass("active");
    //    }
    //});

    $(this).next().addClass("active");
    //$(this).parent().find(".label-hb-input").addClass("active");
});

$(".hb-input").on("focus", function () {
    $(".focus-hb-input").removeClass("active");
    //$.each($(".hb-input"), function () {
    //    if ($(this).val() == "") {
    //        $(this).parent().find(".label-hb-input").removeClass("active");
    //    }
    //});

    $(this).next().addClass("active");
    //$(this).parent().find(".label-hb-input").addClass("active");
});

$(".hb-input").on("focusout", function () {
    if ($(this).val() == '') {
        $(this).next().removeClass("active");
        //$(this).parent().find(".label-hb-input").removeClass("active");
    }
});

//$(".hb-input").on("blur", function () {
//    if ($(this).val() == '') {
//        $(this).next().removeClass("active");
//        $(this).parent().find(".label-hb-input").removeClass("active");
//    } else {
//        $(this).next().addClass("active");
//        $(this).parent().find(".label-hb-input").addClass("active");
//    }
//});

//$(".hb-input").on("change keyup paste", function () {
//    if ($(this).val() == '') {
//        $(this).next().removeClass("active");
//        $(this).parent().find(".label-hb-input").removeClass("active");
//    } else {
//        $(this).next().addClass("active");
//        $(this).parent().find(".label-hb-input").addClass("active");
//    }
//});

//if ($(".hb-input").is(":-webkit-autofill")) {
//    alert();
//}

function preloader() {
    $('#preloader').fadeToggle();
}

function submitGeneral(formId) {
    if ($(formId).valid() == true) {
        preloader();
        $(formId).submit();
    }
}

document.addEventListener('visibilitychange', function logData() {
    if (document.visibilityState === 'visible')
        navigator.sendBeacon('/Home/AddUserActivity?pageId=' + sessionStorage.getItem('PageId'), new FormData());
});

$(document).ready(function () {
    var pageId = sessionStorage.getItem('PageId');
    if (pageId === null) {
        pageId = new Date().getTime();
        sessionStorage.setItem('PageId', pageId);
    }
    navigator.sendBeacon('/Home/AddUserActivity?pageId=' + pageId, new FormData());
});

window.onbeforeunload = function (evt) {
    navigator.sendBeacon('/Home/BeforeUnload?pageId=' + sessionStorage.getItem('PageId'), new FormData());
};