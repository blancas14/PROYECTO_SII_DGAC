$(function () {

    $("#ID_ANO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_MES").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#FECHA_CIERRE").css("width", "100%").kendoDatePicker({
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });

    $("#btnSaveCierre").click(function () {

        //if (valida()) {
            SaveFechaCierre();
        //}

    });

    //$("#frmSavePlanVigilancia").submit(function (e) {
    //    e.preventDefault();

    //    var oCierre = {
    //        XID_CIERRE_PV: $("#XID_CIERRE_PV").val(),
    //        ID_ANO: $.trim($("#ID_ANO").data("kendoComboBox").value()),
    //        ID_MES: $.trim($("#ID_MES").data("kendoComboBox").value()),
    //        FECHA_CIERRE: $("#FECHA_CIERRE").data("kendoDatePicker").value()
    //    };

    //    $.ajax({
    //        type: "POST",
    //        dataType: "json",
    //        url: "/ConfiguracionPV/SavePlanVigilancia",
    //        contentType: "application/json",
    //        data: JSON.stringify(oCierre),
    //        beforeSend: function () {
    //            bloquoteObject();
    //        },
    //        success: function (data) {
                
    //            if (!data.Rpta) {
    //                desbloqObject();
    //                errorAddModelo("divError", "ulListaError", data.Errors);
    //                return;
    //            }

    //            desbloqObject();

    //            bootbox.alert({
    //                message: '<h4 class="text-center">' + data.Message + '</h4>',
    //                callback: function () {
    //                    bloquoteObject();
    //                    $(location).prop("href", "/ConfiguracionPV/IndexPV");
    //                }
    //            });
    //        }
    //    });
    //});

});


function SaveFechaCierre() {

    var o_Cierre = {
        XID_CIERRE_PV: $("#XID_CIERRE_PV").val(),
        ID_ANO: $.trim($("#ID_ANO").data("kendoComboBox").text()),
        ID_MES: $.trim($("#ID_MES").data("kendoComboBox").value()),
        FECHA_CIERRE: $("#FECHA_CIERRE").data("kendoDatePicker").value()
    };


    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/FiestasAno/SaveFechaCierre",
        contentType: "application/json",
        data: JSON.stringify(o_Cierre),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.Rpta) {
                errorAddModelo("divError", "ulListaError", data.Errors);
                desbloqObject();
            } else {
                $("#contenedor").modal('hide');
                //cargarGrid();
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}