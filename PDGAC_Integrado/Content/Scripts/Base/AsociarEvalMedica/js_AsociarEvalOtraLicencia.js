$(document).ready(function () {

    $("#XID_TIPO_TRAMITE").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
        //,
        //change: function () {
        //    var cmb = this;
        //    // selectedIndex of -1 indicates custom value
        //    if (cmb.selectedIndex < 0) {
        //        cmb.value('');
        //    }
        //},
    }).data("kendoComboBox").input.attr("readonly", true);

    cargarGridAsociarEvalOtraLicencia();
});

function cargarGridAsociarEvalOtraLicencia() {
    /*Sin Asociar*/
    $("#gridEvaluacionSinAsociar").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/AsociarEvalMedica/ListarEvalMedAsociarLic",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objNumeroDoc: $('#XNUMERO_DOCUMENTO').val(), objTipoLicencia: $('#XID_TIPO_LICENCIA').val() });
            }
        },
        schema: {
            data: "l_GENM_RES_EVAL_MED_LIC",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_RES_EVAL_EXAMEN: { type: "string" },
                    XID_NRO_EVAL_FICHA: { type: "string" },
                    XDES_TIP_LICENCIA: { type: "string" },
                    XDES_TIP_MOT_EVA_LIC: { type: "string" },
                    XDES_TIP_CLASE: { type: "string" },
                    XDES_RESUL_EVAL: { type: "string" },
                    XFECHA_CARGA: { type: "string" },
                    XFECHA_VENCIMIENTO: { type: "string" },
                    XID_TIPO_MOTIVO_EVA_LIC: { type: "string" },
                    XFLG_EVALUACION: { type: "string" }

                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridEvaluacionSinAsociar").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        selectable: true,
        change: onChangeEvaluacionMedica,
        //height: 400,
        columns: [
            {
                field: "XID_RES_EVAL_EXAMEN",
                title: "ID_RES_EVAL_EXAMEN",
                hidden: true
            }, {
                field: "XID_NRO_EVAL_FICHA",
                title: "ID_NRO_EVAL_FICHA",
                hidden: true
            }, {
                field: "XDES_TIP_LICENCIA",
                title: "TIPO LICENCIA",
                flex: 1
            }, {
                field: "XDES_TIP_MOT_EVA_LIC",
                title: "TIPO EVALUACIÓN",
                flex: 1
            }, {
                field: "XDES_TIP_CLASE",
                title: "CLASE",
                width: 100
            }, {
                field: "XDES_RESUL_EVAL",
                title: "RESULTADO",
                flex: 1
            }, {
                field: "XFECHA_CARGA",
                title: "FECHA CARGA",
                flex: 1
            }, {
                field: "XFECHA_VENCIMIENTO",
                title: "FECHA VENCIMIENTO",
                flex: 1,
                hidden: true
            }, {
                field: "XID_TIPO_MOTIVO_EVA_LIC",
                title: "ID_TIPO_MOTIVO_EVA_LIC",
                flex: 1,
                hidden: true
            },{
                field: "XFLG_EVALUACION",
                title: "FECHA EVALUACION",
                flex: 1,
                hidden: true
            }]
    }).data("kendoGrid");

    ///*Asociadas*/
    //$("#gridEvaluacionAsociada").html('');
    //var dataSource = new kendo.data.DataSource({
    //    transport: {
    //        read: {
    //            async: true,
    //            type: "POST",
    //            url: "/AsociarEvalMedica/ListarEvalAsociarLic",
    //            contentType: "application/json",
    //            dataType: 'json'
    //        },
    //        parameterMap: function (options, operation) {
    //            return JSON.stringify({ objNumeroDoc: $('#XNUMERO_DOCUMENTO').val(), objTipoLicencia: $('#XID_TIPO_LICENCIA').val() });
    //        }
    //    },
    //    schema: {
    //        data: "l_GENM_RES_EVAL_LICENCIA",
    //        total: "pageSize",
    //        type: 'json',
    //        model: {
    //            fields: {
    //                XID_RES_EVAL_EXAMEN: { type: "string" },
    //                XID_NRO_EVAL_FICHA: { type: "string" },
    //                XDES_TIP_LICENCIA: { type: "string" },
    //                XDES_TIP_MOT_EVA_LIC: { type: "string" },
    //                XDES_TIP_CLASE: { type: "string" },
    //                XDES_RESUL_EVAL: { type: "string" },
    //                XFECHA_CARGA: { type: "string" },
    //                XFECHA_VENCIMIENTO: { type: "string" },
    //                XID_TIPO_MOTIVO_EVA_LIC: { type: "string" },
    //                XFLG_EVALUACION: { type: "string" }
    //            }
    //        }
    //    },
    //    serverFiltering: true,
    //    serverSorting: true
    //});

    //var grid = $("#gridEvaluacionAsociada").kendoGrid({

    //    dataSource: dataSource,
    //    scrollable: true,
    //    selectable: true,
    //    change: onChangeAsociarEvaluacion,
    //    //height: 400,
    //    columns: [
    //        {
    //            field: "XID_RES_EVAL_EXAMEN",
    //            title: "ID_RES_EVAL_EXAMEN",
    //            hidden: true
    //        }, {
    //            field: "XID_NRO_EVAL_FICHA",
    //            title: "ID_NRO_EVAL_FICHA",
    //            hidden: true
    //        }, {
    //            field: "XDES_TIP_LICENCIA",
    //            title: "TIPO LICENCIA",
    //            flex: 1
    //        }, {
    //            field: "XDES_TIP_MOT_EVA_LIC",
    //            title: "TIPO EVALUACIÓN",
    //            flex: 1
    //        }, {
    //            field: "XDES_TIP_CLASE",
    //            title: "CLASE",
    //            width: 100
    //        }, {
    //            field: "XDES_RESUL_EVAL",
    //            title: "RESULTADO",
    //            flex: 1
    //        }, {
    //            field: "XFECHA_CARGA",
    //            title: "FECHA CARGA",
    //            flex: 1
    //        }, {
    //            field: "XFECHA_VENCIMIENTO",
    //            title: "FECHA VENCIMIENTO",
    //            flex: 1,
    //            hidden: true
    //        }, {
    //            field: "XID_TIPO_MOTIVO_EVA_LIC",
    //            title: "ID_TIPO_MOTIVO_EVA_LIC",
    //            flex: 1,
    //            hidden: true
    //        }, {
    //            field: "XFLG_EVALUACION",
    //            title: "FECHA EVALUACION",
    //            flex: 1,
    //            hidden: true
    //        }]
    //}).data("kendoGrid");
}

//$(".positave").bind("click", function () {
    
//    $("#txtAsociacion").val('1');
//});
//$(".positava").bind("click", function () {

//    $("#txtAsociacion").val('2');
//});

function validDatosAsociacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_TRAMITE").data("kendoComboBox").value() == null || $("#XID_TIPO_TRAMITE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_TRAMITE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_TRAMITE": [{ ErrorMessage: "Debe seleccionar el tipo de trámite" }] })
    }

    var dataEvaluacionMedica = $("#gridEvaluacionSinAsociar").data("kendoGrid");
    var itemDataEvaluacionMedica = dataEvaluacionMedica.dataItem(dataEvaluacionMedica.select());

    if (itemDataEvaluacionMedica == undefined) {
        flg = false;
        objData.push({ "ID_RES_EVAL_EXAMEN": [{ ErrorMessage: "Seleccione un registro de la tabla" }] })
    }

    if (flg) {
        $("#divErrorAsociarEvalLicencia").hide();
    }
    else {
        $("#divErrorAsociarEvalLicencia").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAsociarEvalLicencia"></ul>');
        errorAddJS("divErrorAsociarEvalLicencia", "ulListaErrorAsociarEvalLicencia", objData)
    }

    return flg;
}

$("#btnRegistrarAsociarEvalMed").bind("click", function () {

    if (validDatosAsociacion()) {
        var dataEvaluacionMedica = $("#gridEvaluacionSinAsociar").data("kendoGrid");
        var itemDataEvaluacionMedica = dataEvaluacionMedica.dataItem(dataEvaluacionMedica.select());

        var T_GEND_LICENCIA_EVA_MED = {
            ID_LICENCIA_EVA_MED: 0,
            ID_LICENCIA: 0,
            ID_PERSONAL_AERONAUTICO: 0,
            ID_RES_EVAL_EXAMEN: 0,
            ID_TRAMITE_EVALUACION: 0,
            NUMERO_CERTIFICADO: 0,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_RES_EVAL_EXAMEN: itemDataEvaluacionMedica.XID_RES_EVAL_EXAMEN,
            XID_LICENCIA: $("#XID_LICENCIA").val().trim(),
            XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val().trim(),
            XID_TRAMITE_EVALUACION: $("#XID_TIPO_TRAMITE").data("kendoComboBox").value(),
            XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val().trim(),
            XID_TIPO_MOTIVO_EVA_LIC: itemDataEvaluacionMedica.XID_TIPO_MOTIVO_EVA_LIC

        }

        var T_GENM_EVALUACION_LIC = {
            ID_EVALUACION_LIC: 0,
            ID_LICENCIA: 0,
            ID_PERSONAL_AERONAUTICO: 0,
            ID_RES_EVAL_EXAMEN: 0,
            ID_TIPO_EVALUACION_LIC: 0,
            FECHA_EXPEDICION: null,
            FECHA_VENCIMIENTO: itemDataEvaluacionMedica.XFECHA_VENCIMIENTO,
            FECHA_PROX_EVALUACION: null,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_LICENCIA: $("#XID_LICENCIA").val().trim(),
            XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val().trim()
        }

        //console.log(T_GEND_LICENCIA_EVA_MED);
        //console.log(T_GENM_EVALUACION_LIC);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/AsociarEvalMedica/SaveAsociarEvalMedica',
            type: 'POST',
            data: JSON.stringify({ objAsociaLincenciaEvalMed: T_GEND_LICENCIA_EVA_MED, objEvaluacionLic: T_GENM_EVALUACION_LIC }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorAsociarEvalLicencia", "ulListaErrorAsociarEvalLicencia", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridLicencia();

                    modalAjaxRequestGet2("/EvaluacionLic/EvaluacionLic", "", "", 'XEVALUALIC=' + data.Id_Evaluacion_Lic);
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }

    //if ($("#txtAsociacion").val() == "1")
    //{        
    //    if (validDatosAsociacion()) {
    //        var dataEvaluacionMedica = $("#gridEvaluacionSinAsociar").data("kendoGrid");
    //        var itemDataEvaluacionMedica = dataEvaluacionMedica.dataItem(dataEvaluacionMedica.select());

    //        if (itemDataEvaluacionMedica != undefined) {
    //            //bootbox.confirm("¿Esta seguro de asociar la Evaluación seleccionada a la Licencia ?", function (res) {
    //               // if (res) {

    //                    var T_GEND_LICENCIA_EVA_MED = {
    //                        ID_LICENCIA_EVA_MED: 0,
    //                        ID_LICENCIA: 0,
    //                        ID_PERSONAL_AERONAUTICO: 0,
    //                        ID_RES_EVAL_EXAMEN: 0,
    //                        ID_TRAMITE_EVALUACION: 0,
    //                        NUMERO_CERTIFICADO: 0,
    //                        ID_USUARIO_REG: null,
    //                        FEC_REG: null,
    //                        ID_USUARIO_ACT: null,
    //                        FEC_ACT: null,
    //                        XID_RES_EVAL_EXAMEN: itemDataEvaluacionMedica.XID_RES_EVAL_EXAMEN,
    //                        XID_LICENCIA: $("#XID_LICENCIA").val().trim(),
    //                        XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val().trim(),
    //                        XID_TRAMITE_EVALUACION: $("#XID_TIPO_TRAMITE").data("kendoComboBox").value(),
    //                        XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val().trim(),
    //                        XID_TIPO_MOTIVO_EVA_LIC: itemDataEvaluacionMedica.XID_TIPO_MOTIVO_EVA_LIC

    //                    }

    //                    var T_GENM_EVALUACION_LIC = {
    //                        ID_EVALUACION_LIC: 0,
    //                        ID_LICENCIA: 0,
    //                        ID_PERSONAL_AERONAUTICO: 0,
    //                        ID_RES_EVAL_EXAMEN: 0,
    //                        ID_TIPO_EVALUACION_LIC: 0,
    //                        FECHA_EXPEDICION: null,
    //                        FECHA_VENCIMIENTO: itemDataEvaluacionMedica.XFECHA_VENCIMIENTO,
    //                        FECHA_PROX_EVALUACION: null,
    //                        ID_USUARIO_REG: null,
    //                        FEC_REG: null,
    //                        ID_USUARIO_ACT: null,
    //                        FEC_ACT: null,
    //                        XID_LICENCIA: $("#XID_LICENCIA").val().trim(),
    //                        XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val().trim()
    //                    }

    //                    console.log(T_GEND_LICENCIA_EVA_MED);
    //                    console.log(T_GENM_EVALUACION_LIC);
                        
    //                    $.ajax({
    //                        datatype: 'json',
    //                        contentType: "application/json",
    //                        url: '/AsociarEvalMedica/SaveAsociarEvalMedica',
    //                        type: 'POST',
    //                        data: JSON.stringify({ objAsociaLincenciaEvalMed: T_GEND_LICENCIA_EVA_MED, objEvaluacionLic: T_GENM_EVALUACION_LIC }),
    //                        beforeSend: function () {
    //                            bloquoteObject();
    //                        },
    //                        success: function (data) {

    //                            console.log(data);
    //                            if (!data.rpta) {
    //                                errorAddModelo("divErrorAsociarEvalLicencia", "ulListaErrorAsociarEvalLicencia", data.errores);
    //                            } else {
    //                                $("#contenedor").modal('hide');
    //                                cargarGridLicencia();

    //                                modalAjaxRequestGet2("/EvaluacionLic/EvaluacionLic", "", "", 'XEVALUALIC=' + data.Id_Evaluacion_Lic);


    //                            }

    //                            desbloqObject();

    //                        }
    //                    }).fail(function (jqxhr, textStatus, error) {
    //                        var err = textStatus + ', ' + error;
    //                        console.log("Request Failed: " + err);
    //                        desbloqObject();
    //                    });
                        
    //                //}
    //           // });
    //        }
    //        else {
    //            bootbox.alert("Seleccione un registro de la tabla");
    //        }
    //    }
    //}
    //else {

    //    console.log('2');
    //    if (validDatosAsociacion()) {

    //        var dataEvaluacionAsociada = $("#gridEvaluacionAsociada").data("kendoGrid");
    //        var itemDataEvaluacionAsociada = dataEvaluacionAsociada.dataItem(dataEvaluacionAsociada.select());
        
    //        if (itemDataEvaluacionAsociada != undefined) {
    //            //bootbox.confirm("¿Esta seguro de asociar la Evaluación seleccionada a la Licencia ?", function (res) {
    //               // if (res) {

    //                    var T_GEND_LICENCIA_EVA_MED = {
    //                        ID_LICENCIA_EVA_MED: 0,
    //                        ID_LICENCIA: 0,
    //                        ID_PERSONAL_AERONAUTICO: 0,
    //                        ID_RES_EVAL_EXAMEN: 0,
    //                        ID_TRAMITE_EVALUACION: 0,
    //                        NUMERO_CERTIFICADO: 0,
    //                        ID_USUARIO_REG: null,
    //                        FEC_REG: null,
    //                        ID_USUARIO_ACT: null,
    //                        FEC_ACT: null,
    //                        XID_RES_EVAL_EXAMEN: itemDataEvaluacionAsociada.XID_RES_EVAL_EXAMEN,
    //                        XID_LICENCIA: $("#XID_LICENCIA").val().trim(),
    //                        XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val().trim(),
    //                        XID_TRAMITE_EVALUACION: $("#XID_TIPO_TRAMITE").data("kendoComboBox").value(),
    //                        XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val().trim(),
    //                        XID_TIPO_MOTIVO_EVA_LIC: itemDataEvaluacionAsociada.XID_TIPO_MOTIVO_EVA_LIC
    //                    }

    //                    var T_GENM_EVALUACION_LIC = {
    //                        ID_EVALUACION_LIC: 0,
    //                        ID_LICENCIA: 0,
    //                        ID_PERSONAL_AERONAUTICO: 0,
    //                        ID_RES_EVAL_EXAMEN: 0,
    //                        ID_TIPO_EVALUACION_LIC: 0,
    //                        FECHA_EXPEDICION: null,
    //                        FECHA_VENCIMIENTO: itemDataEvaluacionAsociada.XFECHA_VENCIMIENTO,
    //                        FECHA_PROX_EVALUACION: null,
    //                        ID_USUARIO_REG: null,
    //                        FEC_REG: null,
    //                        ID_USUARIO_ACT: null,
    //                        FEC_ACT: null,
    //                        XID_LICENCIA: $("#XID_LICENCIA").val().trim(),
    //                        XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val().trim()
    //                    }

    //                    console.log(T_GEND_LICENCIA_EVA_MED);
    //                    console.log(T_GENM_EVALUACION_LIC);
                        
    //                    $.ajax({
    //                        datatype: 'json',
    //                        contentType: "application/json",
    //                        url: '/AsociarEvalMedica/SaveAsociarEvalMedica',
    //                        type: 'POST',
    //                        data: JSON.stringify({ objAsociaLincenciaEvalMed: T_GEND_LICENCIA_EVA_MED, objEvaluacionLic: T_GENM_EVALUACION_LIC }),
    //                        beforeSend: function () {
    //                            bloquoteObject();
    //                        },
    //                        success: function (data) {

    //                            console.log(data);
    //                            if (!data.rpta) {
    //                                errorAddModelo("divErrorAsociarEvalLicencia", "ulListaErrorAsociarEvalLicencia", data.errores);
    //                            } else {
    //                                $("#contenedor").modal('hide');
    //                                cargarGridLicencia();

    //                                modalAjaxRequestGet2("/EvaluacionLic/EvaluacionLic", "", "", 'XEVALUALIC=' + data.Id_Evaluacion_Lic);


    //                            }

    //                            desbloqObject();

    //                        }
    //                    }).fail(function (jqxhr, textStatus, error) {
    //                        var err = textStatus + ', ' + error;
    //                        console.log("Request Failed: " + err);
    //                        desbloqObject();
    //                    });
                        
    //                //}
    //            //});
    //        }
    //        else {
    //            bootbox.alert("Seleccione un registro de la tabla");
    //        }
    //    }

    //}
});

function onChangeEvaluacionMedica(arg) {
    var entityGrid = $("#gridEvaluacionSinAsociar").data("kendoGrid");
    var selectedItem = entityGrid.dataItem(entityGrid.select());

    $.ajax({
        datatype: 'json',
        url: '/AsociarEvalMedica/VerEvaluacionMedicaRpt',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            XID_NRO_EVAL_FICHA: selectedItem.XID_NRO_EVAL_FICHA,
            XOPCIONEVALMED: $("#txtSinAsociar").val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);

            if (!data.rpta) {
                //errorAddModelo("divError", "ulListaError", data.errores);

            } else {
                //$("#reporteOtraEvalSinAsociar").html('<object data="data:application/pdf;base64,' + data.beReporte + '" style=" width: 100%; min-height: 300px;" type="application/pdf"></object>');
                ViewReport("reporteOtraEvalSinAsociar", data.beReporte);
                //$("#reporteOtraEvalSinAsociar").html(data.beReporte);
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

}


//function onChangeAsociarEvaluacion(arg) {
//    var entityGrid = $("#gridEvaluacionAsociada").data('kendoGrid');
//    var selectedItem = entityGrid.dataItem(entityGrid.select());


//    $.ajax({
//        datatype: 'json',
//        url: '/AsociarEvalMedica/VerEvaluacionMedicaRpt',
//        type: 'POST',
//        contentType: "application/json",
//        data: JSON.stringify({
//            XID_NRO_EVAL_FICHA: selectedItem.XID_NRO_EVAL_FICHA,
//            XOPCIONEVALMED: $("#txtSinAsociar").val()
//        }),
//        beforeSend: function () {
//            bloquoteObject();
//        },
//        success: function (data) {
//            console.log(data);

//            if (!data.rpta) {
//                //errorAddModelo("divError", "ulListaError", data.errores);

//            } else {
//                //$("#reporteOtraEvalSinAsociar").html('<object data="data:application/pdf;base64,' + data.beReporte + '" style=" width: 100%; min-height: 300px;" type="application/pdf"></object>');
//                ViewReport("reporteOtroAsociadoLic", data.beReporte);
//                //$("#reporteOtraEvalSinAsociar").html(data.beReporte);
//            }

//            desbloqObject();
//        }
//    }).fail(function (jqxhr, textStatus, error) {
//        var err = textStatus + ', ' + error;
//        desbloqObject();
//    });

//}

//function onChangeAsociarEvaluacionXX(arg) {
//    var entityGrid = $("#gridEvaluacionAsociada").data('kendoGrid');
//    var selectedItem = entityGrid.dataItem(entityGrid.select());


//    $.ajax({
//        datatype: 'json',
//        url: '/AsociarEvalMedica/VerEvaluacionMedicaRpt',
//        type: 'POST',
//        contentType: "application/json",
//        data: JSON.stringify({
//            XID_NRO_EVAL_FICHA: selectedItem.XNUMERO_CERTIFICADO,
//            XOPCIONEVALMED: $("#txtAsociado").val()
//        }),
//        beforeSend: function () {
//            bloquoteObject();
//        },
//        success: function (data) {
//            console.log(data);

//            if (!data.rpta) {
//                //errorAddModelo("divError", "ulListaError", data.errores);

//            } else {
//                //$("#reporteOtroAsociadoLic").html('<object data="data:application/pdf;base64,' + data.beReporte + '" style=" width: 100%; min-height: 300px;" type="application/pdf"></object>');
//                ViewReport("reporteOtroAsociadoLic", data.beReporte);
//                //$("#reporteOtroAsociadoLic").html(data.beReporte);
//            }

//            desbloqObject();
//        }
//    }).fail(function (jqxhr, textStatus, error) {
//        var err = textStatus + ', ' + error;
//        desbloqObject();
//    });

//}