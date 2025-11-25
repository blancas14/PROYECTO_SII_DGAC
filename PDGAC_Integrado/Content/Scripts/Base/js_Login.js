$(document).ready(function () {

    $(window).load(function () {

    });

    $("#CaptchaInputText").addClass("form-control");

    $("#flg_extranet").hide();

});

$("#tab_intranet").on("click", function () {
    $("#login-form input").removeClass("input-validation-error");
    $("#login-form input[type='text']").val("");
    $("#Clave").val("");
    $(".validation-summary-errors").html('');
    $("#flg_extranet").prop("checked", false);
    
});
$("#tab_extranet").on("click", function () {
    $("#login-form input").removeClass("input-validation-error");
    $("#login-form input[type='text']").val("");
    $("#Clave").val("");
    $(".validation-summary-errors").html('');
    $("#flg_extranet").prop("checked", true);
});