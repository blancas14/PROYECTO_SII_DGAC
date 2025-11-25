$(document).ready(function () {

        $("#XID_TIPO_LICENCIA").toggleDisable();
        $("#XID_TIPO_HABILITACION_LIC").toggleDisable();
   
        $("#XID_TIPO_TRIPULACION").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            //select: onSelectGiro,
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    
                    if ($.trim($("#XID_TIPO_TRIPULACION").data("kendoComboBox").value()) != "" && $("#XID_TIPO_TRIPULACION").data("kendoComboBox").value() != null) {                                               
                        $.ajax({
                            datatype: 'json',
                            url: '/NaveLicenciaHabilitacion/GetTipoLicencia',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Index: $.trim($("#XID_TIPO_TRIPULACION").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                console.log(data.data);
                                if (!data.rpta) {
                                    errorAddModelo("divErrorNaveLicHab", "ulListaNaveLicHab", data.errores);
                                } else {
                                    var l_T_Mae_Tipo_licencia = data.data;
                                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
                                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").text("");
                                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").setDataSource();

                                    
                                    var lObjeto = [];
                                    lObjeto.push({
                                        value: "",
                                        text: "[SELECCIONE]"
                                    });
                                    $.each(l_T_Mae_Tipo_licencia, function (index, value) {
                                        var Objeto = {
                                            value: value.XID_TIPO_LICENCIA,
                                            text: value.DESCRIPCION_ESPANOL
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#XID_TIPO_LICENCIA").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);                                    
                                    
                                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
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

        $("#XID_TIPO_LICENCIA").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            //select: onSelectGiro,
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {

                    if ($.trim($("#XID_TIPO_LICENCIA").data("kendoComboBox").value()) != "" && $("#XID_TIPO_LICENCIA").data("kendoComboBox").value() != null) {
                        $.ajax({
                            datatype: 'json',
                            url: '/NaveLicenciaHabilitacion/GetTipoHabilitacion',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Index: $.trim($("#XID_TIPO_LICENCIA").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                console.log(data.data);
                                if (!data.rpta) {
                                    errorAddModelo("divErrorNaveLicHab", "ulListaNaveLicHab", data.errores);
                                } else {
                                    var l_T_Mae_Tipo_Habilitacion_Lic = data.data;
                                    $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").value("");
                                    $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").text("");
                                    $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").setDataSource();


                                    var lObjeto = [];
                                    lObjeto.push({
                                        value: "",
                                        text: "[SELECCIONE]"
                                    });
                                    $.each(l_T_Mae_Tipo_Habilitacion_Lic, function (index, value) {
                                        var Objeto = {
                                            value: value.XID_TIPO_HABILITACION_LIC,
                                            text: value.DESCRIPCION_ESPANOL
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);

                                    $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").enable(true);                                    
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
        
        $("#XID_TIPO_HABILITACION_LIC").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            //select: onSelectGiro,
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        cargarNaveLicenciaHabilitacion();

});

function cargarNaveLicenciaHabilitacion() {

    $("#gridNaveLicenciaHabilitacion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/NaveLicenciaHabilitacion/ListarNaveLicenciaHabilitacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objAeronave_Modelo: $("#XID_TIPO_AERONAVE_MODELO").val().trim(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_GEND_NAVE_LIC_HAB",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_NAVE_LIC_HAB: { type: "string" },
                    DES_AERONAVE: { type: "string" },
                    DES_TIPO_TRIPULACION: { type: "string" },
                    DES_TIPO_LICENCIA: { type: "string" },
                    DES_TIPO_HABILITACION: { type: "string" }
                }
            }
        },
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridNaveLicenciaHabilitacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        //change: onChange,
        columns: [
            {
                field: "XID_NAVE_LIC_HAB",
                title: "ID_NAVE_LIC_HAB",                              
                hidden: true
            }, {
                field: "DES_AERONAVE",
                title: "TIPO AERONAVE MODELO"/*,
                width: 150*/
            }, {
                field: "DES_TIPO_TRIPULACION",
                title: "TIPO TRIPULACION"/*,
                width: 100*/
            }, {
                field: "DES_TIPO_LICENCIA",
                title: "TIPO LICENCIA"/*,
                width: 100*/
            }, {
                field: "DES_TIPO_HABILITACION",
                title: "TIPO HABILITACION"/*,
                width: 150*/
            }]
    }).data("kendoGrid");

}

$("#btnRegistroNaveLicenciaHabilitacion").click(function () {
    if (validDatosNaveLicHab()) {

        var T_GEND_NAVE_LIC_HAB = {
            ID_NAVE_LIC_HAB: 0,            
            FLG_ESTADO: null,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_NAVE_LIC_HAB: $("#XID_NAVE_LIC_HAB").val().trim(),
            XID_TIPO_AERONAVE_MODELO: $("#XID_TIPO_AERONAVE_MODELO").val().trim(),
            XID_TIPO_TRIPULACION: $("#XID_TIPO_TRIPULACION").data("kendoComboBox").value(),
            XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").data("kendoComboBox").value(),
            XID_TIPO_HABILITACION_LIC: $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").value()
        }

        console.log(T_GEND_NAVE_LIC_HAB);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/NaveLicenciaHabilitacion/SaveNaveLicenciaHabilitacion',
            type: 'POST',
            data: JSON.stringify({ objNaveLicHab: T_GEND_NAVE_LIC_HAB }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorNaveLicHab", "ulListaNaveLicHab", data.errores);
                } else {

                    //cargarNaveLicenciaHabilitacion();
                    limpiarNaveLicenciaHabilitacion();
                    $('#gridNaveLicenciaHabilitacion').data('kendoGrid').dataSource.read();
                    $('#gridNaveLicenciaHabilitacion').data('kendoGrid').refresh();
                    $('#gridTipoModeloAeronavePA').data('kendoGrid').dataSource.read();
                    $('#gridTipoModeloAeronavePA').data('kendoGrid').refresh();
                    /*
                    $("#btnVerDocumentos").show();
                    ConsultaDiscrepancia();
                    cargarDocumentoDiscrepancia();
                    AgregarDocumento();
                    */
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

function limpiarNaveLicenciaHabilitacion() {
    
    $("#XID_TIPO_TRIPULACION").data("kendoComboBox").value("");
    $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
    $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").value("");
    $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(false);
    $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").enable(false);
}

function validDatosNaveLicHab() {
   
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    
   
    if ($("#XID_TIPO_TRIPULACION").data("kendoComboBox").value() == null || $("#XID_TIPO_TRIPULACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_TRIPULACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_TRIPULACION": [{ ErrorMessage: "Debe seleccionar el tipo de tripulación" }] })
    }
    if ($("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == null || $("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_LICENCIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "Debe seleccionar el tipo de licencia" }] })
    }
    if ($("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").value() == null || $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_HABILITACION_LIC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_HABILITACION_LIC": [{ ErrorMessage: "Debe seleccionar el tipo de habilitación" }] })
    }
    if (flg) {
        $("#divErrorNaveLicHab").hide();
    }
    else {
        $("#divErrorNaveLicHab").html('<strong>No se puede grabar</strong><ul id="ulListaNaveLicHab"></ul>');
        errorAddJS("divErrorNaveLicHab", "ulListaNaveLicHab", objData)
    }

    return flg;
}

function onChange(arg) {
    var entityGrid = $("#gridNaveLicenciaHabilitacion").data("kendoGrid");
    var selectedItem = entityGrid.dataItem(entityGrid.select());

    DataNaveLicenciaHabilitacion(selectedItem.XID_NAVE_LIC_HAB);
}

function DataNaveLicenciaHabilitacion(obj) {
    $.ajax({
        datatype: 'json',
        url: '/NaveLicenciaHabilitacion/CargarNaveLicenciaHabilitacion',
        contentType: "application/json",
        type: 'POST',
        data: JSON.stringify({ ObjIdNaveLicenciaHabilitacion: obj }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            var l_CargarNaveLicenciaHabilitacion = data.l_CargarNaveLicenciaHabilitacion
            console.log(l_CargarDocumentoDiscrepancia[0]);
            $("#NRO_DOC").val(l_CargarDocumentoDiscrepancia[0].XNRO_DOC);
            $("#DESCRIPCION").val(l_CargarDocumentoDiscrepancia[0].DESCRIPCION);
            $("#FEC_EXTENSION").data("kendoDatePicker").value(l_CargarDocumentoDiscrepancia[0].FEC_EXTENSION);
            $("#FEC_DOCUMENTO").data("kendoDatePicker").value(l_CargarDocumentoDiscrepancia[0].FEC_DOCUMENTO);

            $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value(l_CargarDocumentoDiscrepancia[0].XID_DOCUMENTO_DISCREPANCIA);
            $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").text(l_CargarDocumentoDiscrepancia[0].DES_TIP_DOCU_DS);

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}

$("#btnEliminarNaveLicenciaHabilitacion").click(function () {
    
    var dataDetalleNaveLicenciaHabilitacion = $("#gridNaveLicenciaHabilitacion").data("kendoGrid");
    var itemDataNaveLicenciaHabilitacion = dataDetalleNaveLicenciaHabilitacion.dataItem(dataDetalleNaveLicenciaHabilitacion.select());
    if (itemDataNaveLicenciaHabilitacion != undefined) {

        var T_GEND_NAVE_LIC_HAB = {
            ID_NAVE_LIC_HAB: 0,
            FLG_ESTADO: null,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_NAVE_LIC_HAB: itemDataNaveLicenciaHabilitacion.XID_NAVE_LIC_HAB,
           
        }
        console.log(T_GEND_NAVE_LIC_HAB);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/NaveLicenciaHabilitacion/EliminarNaveLicenciaHabilitacion',
            type: 'POST',
            data: JSON.stringify({ objNaveLicHab: T_GEND_NAVE_LIC_HAB }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorNaveLicHab", "ulListaNaveLicHab", data.errores);
                } else {

                    cargarNaveLicenciaHabilitacion();
                    limpiarNaveLicenciaHabilitacion();
                    
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });


    }
    else {
        bootbox.alert("Seleccione un registro de la tabla");
    }
        
});