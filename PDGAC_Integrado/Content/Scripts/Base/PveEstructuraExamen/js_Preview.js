$(function () {
    $FRMPREVIEWESTRUCTURAEXAMENPVE = $("#frmPreviewEstructuraExamenPve");

    $(".siguiente", $FRMPREVIEWESTRUCTURAEXAMENPVE).click(function (e) {
        e.preventDefault();
        $("#preview", $FRMPREVIEWESTRUCTURAEXAMENPVE).carousel("next");
    });

    $(".anterior", $FRMPREVIEWESTRUCTURAEXAMENPVE).click(function (e) {
        e.preventDefault();
        $("#preview", $FRMPREVIEWESTRUCTURAEXAMENPVE).carousel("prev");
    });

    $("#preview", $FRMPREVIEWESTRUCTURAEXAMENPVE).on("slide.bs.carousel", function (e) {
        $("video", $FRMPREVIEWESTRUCTURAEXAMENPVE).each(function () {
            $(this).get(0).pause();
        });
        $("audio", $FRMPREVIEWESTRUCTURAEXAMENPVE).each(function () {
            $(this).parent(".audio-player-container")
                .find(".fa")
                .removeClass("fa-volume-up")
                .addClass("fa-volume-off");
            $(this).get(0).pause();
            $(this).get(0).currentTime = 0
            $(this).parent(".audio-player-container")
                .find(".volume").text("[Activar]");
            $(this).parent(".audio-player-container").data("play", "0");
        });
    });

    $(".audio-player-container .volume", $FRMPREVIEWESTRUCTURAEXAMENPVE).click(function (e) {
        e.preventDefault();
        var play = $(this).parent().data("play");
        if (play == "0") {
            $(this).parent()
                .find(".fa")
                .removeClass("fa-volume-off")
                .addClass("fa-volume-up");
            $(this).parent()
                .find("audio")
                .get(0)
                .play();
            $(this).text("[Mute]");
            $(this).parent().data("play", "1");
        } else {
            $(this).parent()
                .find(".fa")
                .removeClass("fa-volume-up")
                .addClass("fa-volume-off");
            $(this).parent()
                .find("audio")
                .get(0)
                .pause();
            $(this).text("[Activar]");
            $(this).parent().data("play", "0");
        }
    });

    $("#contenedor").on("hidden.bs.modal", function (e) {
        $("video", $FRMPREVIEWESTRUCTURAEXAMENPVE).each(function () {
            $(this).get(0).pause();
        });
        $("audio", $FRMPREVIEWESTRUCTURAEXAMENPVE).each(function () {
            $(this).get(0).pause();
        });
    });
});