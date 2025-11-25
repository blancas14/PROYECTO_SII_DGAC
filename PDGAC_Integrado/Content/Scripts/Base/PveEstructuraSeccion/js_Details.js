$(function () {
    $(".play-btn").click(function (e) {
        e.preventDefault();
        var $btn = $(this);
        var audio = $btn.find("audio")[0];
        var icon = $btn.find("i");
        var estado = $btn.data("play");
        if (estado == 1) {
            audio.pause();
            $btn.data("play", "0")
            icon.removeClass("fa-volume-up").addClass("fa-volume-off");
        } else {
            $(".play-btn").each(function () {
                var otherAudio = $(this).find("audio")[0];
                if (otherAudio && !otherAudio.paused) {
                    otherAudio.pause();
                    $(this).data("play", "0");
                    $(this).find('i').removeClass("fa-volume-up").addClass("fa-volume-off");
                }
            });
            audio.play();
            $btn.data("play", "1");
            icon.removeClass("fa-volume-off").addClass("fa-volume-up");
            audio.onended = function () {
                $btn.data("play", "0");
                icon.removeClass("fa-volume-up").addClass("fa-volume-off");
            };
        }
    });

    $("#contenedor").on("hidden.bs.modal", function (e) {
        $(this).find("audio").each(function () {
            this.pause();
            this.currentTime = 0;
        });
        $(this).find("video").each(function () {
            this.pause();
            this.currentTime = 0;
        });
    });
});