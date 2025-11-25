$(document).ready(function () {

    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();

    $("#periodo").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

});