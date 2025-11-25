$(document).ready(function () {

    VerificaEstadoAccion();

    $("#XID_TIPO_DOC_TRAMITE").change(function () {

        if (GetFlgTipoDoc($(this).val())) {
            $(".carac_tramite").hide();
            $("#str_doc_sometimiento").show();
            $("#str_doc_sometimiento").focus();
        }
        else {
            $("#str_doc_sometimiento").hide();
            $(".carac_tramite").show();
            $("#STR_DOCUMENTO").focus();
        }

    });


});
$(function () {


    $("#FEC_EMISION").css("width", "100%").kendoDatePicker();

    $("#XID_UNIDAD_ACCION").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_UNIDAD_ACCION",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/BandejaInfraccion/VerificaCierre",
                data: {
                    XID_UNIDAD_ACCION: dataItem.XID_UNIDAD_ACCION
                },
                success: function (data) {
                    console.log(data);
                    if (data.rpta) {
                        RealizaCierre();
                    }
                    else {
                        Realiza_Accion_Comun();
                    }
                }
            });
        }
    });

    $("#XID_TIPO_DOC_TRAMITE").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_DOC_TRAMITE",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_ANO_ACCION").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XANO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });


    $("#XID_RUTA_INFRACCION").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_RUTA_INFRACCION",
        filter: "contains",
        change: function () {



            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

        },
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());

            if (dataItem.XID_RUTA_INFRACCION.length > 0)
            {
                //LISTAMOS LAS ACCIONES
                $.ajax({
                    dataType: "json",
                    url: "/BandejaInfraccion/ListarEstados",
                    data: {
                        XID_RUTA_INFRACCION: dataItem.XID_RUTA_INFRACCION
                    },
                    success: function (data) {
                        var options = [{
                            XID_UNIDAD_ACCION: "",
                            DESCRIPCION: "[SELECCIONE]"
                        }];
                        $.each(data, function (i, item) {
                            var option = {
                                XID_UNIDAD_ACCION: item.XID_UNIDAD_ACCION,
                                DESCRIPCION: item.DESCRIPCION
                            }
                            options.push(option)
                        });

                        var select = $("#XID_UNIDAD_ACCION").data("kendoComboBox");
                        select.setDataSource(options);
                        select.value([]);
                    }
                });
            }
            else {
                var options = [];
                var select = $("#XID_UNIDAD_ACCION").data("kendoComboBox");
                select.setDataSource(options);
                select.value([]);
            }
            




        }
    });


});

function VerificaEstadoAccion() {
    var id_accion = $("#XID_UNIDAD_ACCION").val();

    $.ajax({
        dataType: "json",
        url: "/BandejaInfraccion/VerificaCierre",
        data: {
            XID_UNIDAD_ACCION: id_accion
        },
        success: function (data) {
            console.log(data);
            if (data.rpta) {
                RealizaCierre();
            }
            else {
                Realiza_Accion_Comun();
            }
        }
    });
}

function RealizaCierre() {
    $("#doc_tramite").hide();
    $("#data_obs").show();
    $("#lblnombre_fecha").html('Fecha de Cierre :');
}

function Realiza_Accion_Comun() {
    $("#doc_tramite").show();
    $("#data_obs").hide();
    $("#OBSERVACION").val('');
    $("#lblnombre_fecha").html('Fecha del Documento :');
}

function ValidaInformacion(o_T_GEND_DETALLE_INFRACCION) {

    var StrMessage = '';

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/BandejaInfraccion/ValidaInformacion',
        type: 'POST',
        async:false,
        data: JSON.stringify({ objDetaleInfraccion: o_T_GEND_DETALLE_INFRACCION }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {


            if (!data.rpta) {
                errorAddModelo("divErrorAccion", "ulListaErrorAccion", data.errores);
            } else {
                StrMessage = data.errores;
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

    return StrMessage;
}


$("#btnRegistrarAccion").click(function () {


        var o_T_GEND_DETALLE_INFRACCION = {

            ID_DETALLE_INFRACCION: 0,
            XID_DETALLE_INFRACCION: $("#XID_DETALLE_PASO").val(),
            XID_INFRACCION: $("#XID_INFRACCION_LISTA").val().trim(),
            NUM_PASO: '00',
            XID_RUTA_INFRACCION: $("#XID_RUTA_INFRACCION").val().trim(),
            XID_UNIDAD_ACCION: $("#XID_UNIDAD_ACCION").val(),
            XID_TIPO_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").val().trim(),
            NUM_DOCU: $("#NUM_DOCU").val(),
            XANO: $("#XID_ANO_ACCION").val(),
            SEGMENT_DOC: $("#SEGMENT_DOC").val(),
            STR_DOCUMENTO: $("#STR_DOCUMENTO").val(),
            FEC_EMISION: $("#FEC_EMISION").val(),
            OBSERVACION: $("#OBSERVACION").val(),
            FLG_ESTADO: true,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null
        }

        console.log(o_T_GEND_DETALLE_INFRACCION);

        var str_Mesage = ValidaInformacion(o_T_GEND_DETALLE_INFRACCION);

        bootbox.confirm(str_Mesage, function (result) {
            if (result) {

                
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/BandejaInfraccion/SaveaccionMulti',
                    type: 'POST',
                    data: JSON.stringify({ objDetaleInfraccion: o_T_GEND_DETALLE_INFRACCION }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
    
                        console.log(data.errores.length);
    
                        var cont = 0;
                        $.each(data.errores, function () {
                            cont++;
                        });
                        console.log(cont);
    
                        if (cont > 0) {
                            errorAddModelo("divErrorAccion", "ulListaErrorAccion", data.errores);
                        }
                        else {
                            $("#contenedor").modal('hide');
                            $("#contenedor2").modal('hide');
                            //RECARMOS LA GRILLA
                            //cargarGridInfraccion();
                            cargarGridBandeja();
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


});


function GetFlgTipoDoc(_docSometimiento) {
    var result = false;
    $.ajax({
        dataType: "json",
        async: false,
        url: "/InfraccionAereo/EvaluaDocSometimiento",
        data: {
            XID_DOC_ORIGEN: _docSometimiento
        },
        success: function (data) {
            result = data;
        }
    });

    console.log(result);

    return result;
}