$(document).ready(function () {
    
   

    $("#XPERSONAJURIDICA").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            $("#CalendarContainer").html('');
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XCIUDAD").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        /*open: function () {
            $("#XCIUDAD").data("kendoComboBox").value("");
            $("#XCIUDAD").data("kendoComboBox").text("");
        },*/
        change: function () {
            $("#CalendarContainer").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');

                var lObjetopj = [];
                multiselect = $("#XPERSONAJURIDICA").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetopj);
                multiselect.value([]);
            }
            else {
                if ($.trim($("#XCIUDAD").data("kendoComboBox").value()) != "" && $("#XCIUDAD").data("kendoComboBox").value() != null)
                {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaAnualAvsec/LugarEmpGiro',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XCIUDAD: $.trim($("#XCIUDAD").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorPlanAnual", "ulListaErrorPlanAnual", data.errores);
                            } else {

                                
                                var lObjeto = [];
                                multiselect = $("#XPERSONAJURIDICA").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                                $.each(data.data, function (index, value) {
                                    var Objeto = {
                                        value: value.XPERSONAJURIDICA,
                                        text: value.RAZON_SOCIAL
                                    }
                                    lObjeto.push(Objeto);
                                });

                                var select = $("#XPERSONAJURIDICA").data("kendoMultiSelect");
                                select.setDataSource(lObjeto);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {
                    console.log('2');
                    var lObjeto = [];
                    multiselect = $("#XPERSONAJURIDICA").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }

            }
        }
    });

    $("#ID_MES").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_MES",
        /*open: function () {
            $("#ID_MES").data("kendoComboBox").value("");
            $("#ID_MES").data("kendoComboBox").text("");
        },*/
        change: function () {
            var cmb = this;
            $("#CalendarContainer").html('');
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
   
    
});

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

function validaSearchForm() {
    var valido = $("#XCIUDAD").val() && $("#XCIUDAD").val() && $("#ID_MES").val() && $("#XPERSONAJURIDICA").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Todos los Campos son Obligatorios");
        $.unblockUI();
        js_exit();
    }

    return valido;
}


function errorAddModeloKendo(divError, listaError, elmContenedor, errorData) {
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();
    $("#" + elmContenedor).find(".k-widget").removeClass("valError");
    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                $("#" + listaError).append("<li>" + value + "</li>");
            }
            else {
                $("#" + elmContenedor).find("." + key).addClass("valError");
                $("#" + listaError).append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
            }
        }
    });
}