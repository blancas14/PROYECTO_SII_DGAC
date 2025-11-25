$(function () {
    $("#contenedor").on("hidden.bs.modal", function (e) {
        $("#playerFileEnunciado").length && $("#playerFileEnunciado").get(0).pause();
    });

    $("#contenedor").on("hidden.bs.modal", function (e) {
        $("#playerAudioIntro").length && $("#playerAudioIntro").get(0).pause();
    });
});