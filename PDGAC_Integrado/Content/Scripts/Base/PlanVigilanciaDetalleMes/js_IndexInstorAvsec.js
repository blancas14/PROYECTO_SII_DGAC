$(document).ready(function () {
    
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
            
            var lObjeto = [];
            multiselect = $("#XCIUDAD").data("kendoComboBox");
            multiselect.setDataSource(lObjeto);
            multiselect.value([]);

            var lObjetopj = [];
            multiselect = $("#XPERSONAJURIDICA").data("kendoMultiSelect");
            multiselect.setDataSource(lObjetopj);
            multiselect.value([]);

        }
        else{
            if ($.trim($("#ID_MES").data("kendoComboBox").value()) != "" && $("#ID_MES").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/PlanVigilanciaAnualAvsec/LugarMesInsp',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        XMES: $.trim($("#ID_MES").data("kendoComboBox").value()),
                        DESCRIPCION_ANO: $("#DESCRIPCION_ANO").val()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorPlanAnual", "ulListaErrorPlanAnual", data.errores);
                        } else {

                            var lObjeto = [];
                            multiselect = $("#XCIUDAD").data("kendoComboBox");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            var lObjetopj = [];
                            multiselect = $("#XPERSONAJURIDICA").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetopj);
                            multiselect.value([]);

                            /*
                            var Objeto = [{
                                value: "",
                                text: ""
                            }];
                            */
                            $.each(data.data, function (index, value) {
                                lObjeto.push({
                                    value: value.XCIUDAD,
                                    text: value.DESCRIPCION
                                });/*
                                var Objeto = {
                                    value: value.XCIUDAD,
                                    text: value.DESCRIPCION
                                }
                                lObjeto.push(Objeto);
                                */
                            });

                            var select = $("#XCIUDAD").data("kendoComboBox");
                            select.setDataSource(lObjeto);
                            select.value([]);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
        }

        }
    });

    $("#ID_MES").data("kendoComboBox").trigger("change");
    
    $("#XCIUDAD").css("width", "100%").kendoComboBox({
       // placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        /*open: function () {
            $("#XCIUDAD").data("kendoComboBox").value("");
            $("#XCIUDAD").data("kendoComboBox").text("");
        },*/
        change: function () {
            console.log('99');
            var cmbx = this;
            console.log(cmbx.selectedIndex);
            $("#CalendarContainer").html('');

            if (cmbx.selectedIndex < 0) {
                cmbx.value('');

                var lObjetopj = [];
                multiselect = $("#XPERSONAJURIDICA").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetopj);
                multiselect.value([]);
            }
            else {                
                if (($.trim($("#ID_MES").data("kendoComboBox").value()) != "" && $("#ID_MES").data("kendoComboBox").value() != null) ||
                    ($.trim($("#XCIUDAD").data("kendoComboBox").value()) != "" && $("#XCIUDAD").data("kendoComboBox").value() != null)
                    ) {
                    //if (this.value() && this.value().trim().length > 0) {
                    console.log('1');
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanVigilanciaAnualAvsec/LugarEmpGiroInsp',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XCIUDAD: $.trim($("#XCIUDAD").data("kendoComboBox").value()),
                            DESCRIPCION_ANO: $("#DESCRIPCION_ANO").val(),
                            XIDMES: $("#ID_MES").data("kendoComboBox").value()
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
            }
        }
    });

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