$(document).ready(function () {
    $("#FFEC_REG").css("width", "100%").kendoDatePicker({
        format: "dd/MM/yyyy",
        depth: "year",
        start: "year",
        change: onChange
    });

    var todayDate = kendo.toString(kendo.parseDate(new Date()), 'dd/MM/yyyy');
    $("#FFEC_REG").data("kendoDatePicker").value(todayDate);

    function onChange() {
        var st_date = kendo.toString(this.value(), 'd');
        UploadCalendar(st_date);

    }
    
    $('body').on("click", ".fc-prev-button", function () {
        $(".lblInfo").html('-');
        $("#btnAtenderCal").prop("disabled", true);
        $("#btnAtenderCal").attr("data-value", '');
    });
    $('body').on("click", ".fc-next-button", function () {
        $(".lblInfo").html('-');
        $("#btnAtenderCal").prop("disabled", true);
        $("#btnAtenderCal").attr("data-value", '');
    });
    $('body').on("click", ".fc-today-button", function () {
        $(".lblInfo").html('-');
        $("#btnAtenderCal").prop("disabled", true);
        $("#btnAtenderCal").attr("data-value", '');
    });
    
});

function validaSearchForm() {
    var valido = $("#FFEC_REG").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Debe Seleccionar un Mes Valido");
        $.unblockUI();
        js_exit();
    }

    return valido;
}


function isTrue(obj) {
    if (obj == "") {
        return false;
    } else if (obj == null) {
        return false;
    } else if (obj == 0) {
        return false;
    } else if (obj === false) {
        return false;
    } else {
        return true;
    }
}

function UploadCalendar(st_date) {

    if (st_date != null) {
        console.log(st_date);
    }

}







