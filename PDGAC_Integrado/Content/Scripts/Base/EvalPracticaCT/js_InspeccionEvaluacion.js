$(document).ready(function () {

    var aaaa = $("#o_GENM_PROGRAMACION_EVALUACION_DESC_ANO").val();
    var mm = $("#o_GENM_PROGRAMACION_EVALUACION_ID_MES").val();

    $("#FECHA_INSPECCION").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            console.log(value);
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

    $("#ID_AERONAVE_PA").kendoComboBox({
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

    $("#ID_TIPO_LUGAR").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                var selected = cmb.value();
                $(".optOrdenInspeccion").css("display", "none");

                switch (selected) {
                    case "883":
                        $("#optAerodromoOrdenInspeccion").css("display", "block");
                        break;
                    case "901":
                        $("#optHelipuertoOrdenInspeccion").css("display", "block");
                        break;
                    case "902":
                        $("#optUbigeoNacionalOrdenInspeccion").css("display", "block");
                        break;
                }

            }
        }
    });

    $("#ID_AERODROMO_INICIO").kendoComboBox({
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

    $("#ID_AERODROMO_FIN").kendoComboBox({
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

    $("#ID_HELIPUERTO_INICIO").kendoComboBox({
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

    $("#ID_HELIPUERTO_FIN").kendoComboBox({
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

    $("#XDEPARTAMENTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()) != "" && $("#XDEPARTAMENTO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/EvalPracticaCT/ComboProvincia",
                        data: {
                            XDEPARTAMENTO: $("#XDEPARTAMENTO").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            var T_GENM_PROVINCIA = data.T_GENM_PROVINCIA;

                            //console.log(T_GENM_PROVINCIA);

                            var lObjetoProvincia = [];
                            var multiselectProv = $("#XPROVINCIA").data("kendoComboBox");
                            multiselectProv.setDataSource(lObjetoProvincia);
                            multiselectProv.value([]);

                            var lObjetoDistrito = [];
                            var multiselectDis = $("#XDISTRITO").data("kendoComboBox");
                            multiselectDis.setDataSource(lObjetoDistrito);
                            multiselectDis.value([]);

                            lObjetoProvincia.push({
                                value: "",
                                text: "[SELECCIONE]"
                            });

                            $.each(T_GENM_PROVINCIA, function (index, value) {
                                var Objeto = {
                                    value: value.XPROVINCIA,
                                    text: value.DESCRIPCION
                                }
                                lObjetoProvincia.push(Objeto);
                            });
                            var multiselect = $("#XPROVINCIA").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoProvincia);
                            multiselect.value([]);
                            
                            desbloqObject();
                        }
                    });
                }
            }
        }
    });

    $("#XPROVINCIA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#XPROVINCIA").data("kendoComboBox").value()) != "" && $("#XPROVINCIA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/EvalPracticaCT/ComboDistrito",
                        data: {
                            XPROVINCIA: $("#XPROVINCIA").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            var T_GENM_DISTRITO = data.T_GENM_DISTRITO;

                            //console.log(T_GENM_PROVINCIA);
                                                        
                            var lObjetoDistrito = [];
                            var multiselectDis = $("#XDISTRITO").data("kendoComboBox");
                            multiselectDis.setDataSource(lObjetoDistrito);
                            multiselectDis.value([]);

                            lObjetoDistrito.push({
                                value: "",
                                text: "[SELECCIONE]"
                            });

                            $.each(T_GENM_DISTRITO, function (index, value) {
                                var Objeto = {
                                    value: value.XDISTRITO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoDistrito.push(Objeto);
                            });
                            var multiselect = $("#XDISTRITO").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoDistrito);
                            multiselect.value([]);

                            desbloqObject();
                        }
                    });
                }

            }
        }
    });

    $("#XDISTRITO").kendoComboBox({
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

    $("#btnRegistrarInspeccion").click(function () {
        saveEvaluacion();
    });

});

function saveEvaluacion() {



    if (validEvaluacion()) {

        bootbox.confirm("¿Estas seguro de registrar la Inspeccion de la Evaluacion Practica?. Una vez guardado no podrá modificar el registro", function (result) {
            if (result) {
                var KDPFECHA_INSPECCION = $("#FECHA_INSPECCION").data("kendoDatePicker");
                var FECHA_INSPECCION = new Date(1999, 1, 1);
                FECHA_INSPECCION = KDPFECHA_INSPECCION.value();

                var T_GENM_INSPECCION_EVALUACION = {
                    XID_INSPECCION_EVALUACION: $("#XID_INSPECCION_EVALUACION").val().trim(),
                    XID_PROGRAMACION_EVALUACION: $("#XID_PROGRAMACION_EVALUACION").val().trim(),
                    XID_EVAL_PRACTICA_ONLINE: $("#XID_EVAL_PRACTICA_ONLINE").val().trim(),
                    XID_INSPECCION_EVALUACION: $("#XID_INSPECCION_EVALUACION").val().trim(),
                    FECHA_INSPECCION: FECHA_INSPECCION,
                    ID_TIPO_LUGAR: $("#ID_TIPO_LUGAR").val(),
                    ID_AERODROMO_INICIO: $("#ID_AERODROMO_INICIO").val(),
                    ID_AERODROMO_FIN: $("#ID_AERODROMO_FIN").val(),
                    ID_HELIPUERTO_INICIO: $("#ID_HELIPUERTO_INICIO").val(),
                    ID_HELIPUERTO_FIN: $("#ID_HELIPUERTO_FIN").val(),
                    XDEPARTAMENTO: $("#XDEPARTAMENTO").val(),
                    XPROVINCIA: $("#XPROVINCIA").val(),
                    XDISTRITO: $("#XDISTRITO").val(),
                    OBSERVACION: $("#OBSERVACION").val(),
                    XMATRICULA: $("#ID_AERONAVE_PA").val()
                }


                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/EvalPracticaCT/SaveInspeccionEval',
                    type: 'POST',
                    data: JSON.stringify({ objInspeccionEval: T_GENM_INSPECCION_EVALUACION }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                        } else {

                            $("#contenedor").modal('hide');
                            $("#btnRepeat").click();

                        }

                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });
            }
        });
        
    }

}


function validEvaluacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var lugar = $("#ID_TIPO_LUGAR").data("kendoComboBox").value();

    if ($("#FECHA_INSPECCION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INSPECCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSPECCION": [{ ErrorMessage: "Debe ingresar una fecha valida para la de fecha de inspección" }] })
    }

    if ($("#ID_AERONAVE_PA").data("kendoComboBox").value() == null || $("#ID_AERONAVE_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERONAVE_PA": [{ ErrorMessage: "Debe seleccionar una matricula" }] })
    }

    if ($("#ID_TIPO_LUGAR").data("kendoComboBox").value() == null || $("#ID_TIPO_LUGAR").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_LUGAR_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_LUGAR": [{ ErrorMessage: "Debe seleccionar el lugar de inspección" }] })
    } else {

        if (lugar == 883) {

            if ($("#ID_AERODROMO_INICIO").data("kendoComboBox").value() == null || $("#ID_AERODROMO_INICIO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_AERODROMO_INICIO_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_AERODROMO_INICIO": [{ ErrorMessage: "Debe seleccionar el aerodromo de inicio" }] })
            }

            if ($("#ID_AERODROMO_FIN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_FIN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_AERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_AERODROMO_FIN": [{ ErrorMessage: "Debe seleccionar el aerodromo de fin" }] })
            }

        } else if (lugar == 901) {

            if ($("#ID_HELIPUERTO_INICIO").data("kendoComboBox").value() == null || $("#ID_HELIPUERTO_INICIO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_HELIPUERTO_INICIO_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_HELIPUERTO_INICIO": [{ ErrorMessage: "Debe seleccionar el helipuerto de inicio" }] })
            }

            if ($("#ID_HELIPUERTO_FIN").data("kendoComboBox").value() == null || $("#ID_HELIPUERTO_FIN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_HELIPUERTO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_HELIPUERTO_FIN": [{ ErrorMessage: "Debe seleccionar el helipuerto de fin" }] })
            }

        } else if (lugar == 902) {

            if ($("#XDEPARTAMENTO").data("kendoComboBox").value() == null || $("#XDEPARTAMENTO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe seleccionar el departamento" }] })
            }

            if ($("#XPROVINCIA").data("kendoComboBox").value() == null || $("#XPROVINCIA").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XPROVINCIA": [{ ErrorMessage: "Debe seleccionar la provincia" }] })
            }

            if ($("#XDISTRITO").data("kendoComboBox").value() == null || $("#XDISTRITO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XDISTRITO": [{ ErrorMessage: "Debe seleccionar el distrito" }] })
            }

        }

    }
         
    
    if (flg) {
        $("#divErrorInspeccion").hide();
    }
    else {
        $("#divErrorInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInspeccion"></ul>');
        errorAddJS("divErrorInspeccion", "ulListaErrorInspeccion", objData)
    }

    return flg;
}