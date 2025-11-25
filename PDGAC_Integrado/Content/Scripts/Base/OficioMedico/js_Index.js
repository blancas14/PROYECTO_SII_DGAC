$(document).ready(function () {
    
    $("#XID_ACRONIMO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_CONTACTO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_FIRMA_OFICIO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_CARGO_FIRMA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    var todayO = new Date();

    $("#FECHA_OFICIO").css("width", "100%").kendoDatePicker({
        max: todayO,
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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


    $("#ID_OFICIO_REF").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    loadOficio();

    $("#btnRegistroOficio").bind("click", function () {
        saveOficioLista();
    });


    $("#gridVerOficios").on("click", ".k-grid-EditarOficio", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/OficioMedico/EditarOficio',
            type: 'POST',
            data: JSON.stringify({ Index: dataItem.XID_OFICIO_MEDICO, Id_Inspeccion: $("#XID_INSPECCION_MEDICO").val() }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                } else {
                    var obj = data.l_Oficio
                    console.log(obj);
                    $("#XID_OFICIO_MEDICO").val(obj.XID_OFICIO_MEDICO);
                    $("#NUMERO_OFICIO").val(obj.NUMERO_OFICIO);
                    $("#SIGLAS_OFICIO").val(obj.SIGLAS_OFICIO);
                    $("#FECHA_OFICIO").data("kendoDatePicker").value(obj.FECHA_OFICIO);
                    $("#XID_ACRONIMO").data("kendoComboBox").value(obj.XID_ACRONIMO);
                    $("#XID_CONTACTO").data("kendoComboBox").value(obj.XID_CONTACTO);
                    $("#DIRECCION_OFICIO").val(obj.DIRECCION_OFICIO);
                    $("#CONSIDERACION_1").val(obj.CONSIDERACION_1);
                    $("#CONSIDERACION_2").val(obj.CONSIDERACION_2);
                    $("#CONCLUSION_1").val(obj.CONCLUSION_1);
                    $("#CONCLUSION_2").val(obj.CONCLUSION_2);
                    $("#CONCLUSION_3").val(obj.CONCLUSION_3);
                    $("#XID_FIRMA_OFICIO").data("kendoComboBox").value(obj.XID_FIRMA_OFICIO);
                    $("#XID_CARGO_FIRMA").data("kendoComboBox").value(obj.XID_CARGO_FIRMA);

                    $("#ID_OFICIO_REF").data("kendoMultiSelect").value(obj.ID_OFICIO_REF);
                    
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    });

    $("#gridVerOficios").on("click", ".k-grid-ValidarOficio", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $("#divErrorOficio").hide();

        bootbox.confirm("¿Desea validar el oficio?", function (res) {
            if (res) {
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/OficioMedico/ValidarOficio',
                    type: 'POST',
                    data: JSON.stringify({
                        Index: dataItem.XID_OFICIO_MEDICO,
                        Inspeccion: $("#XID_INSPECCION_MEDICO").val()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        //console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                        } else {
                            ConsultaDiscrepancia();
                            $('#gridVerOficios').data('kendoGrid').dataSource.read();
                            $("#gridVerOficios").data("kendoGrid").refresh();
                            $("#btnLevExtension").show();
                            $("#btnVerDiscrepancia").show();
                            $("#btnDiscrepanciaMed").hide();
                            $("#btnAddDiscrepancia").hide();
                            $("#btnModifyDiscrepancia").hide();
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

    $("#gridVerOficios").on("click", ".k-grid-DescargarOficio", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        var strRuta = "/OficioMedico/DescargarOficio?"
        strRuta += "Index=" + dataItem.XID_OFICIO_MEDICO;
        strRuta += "&Id_Tipo_Reporte=" + 0;

        window.open(strRuta);

    });
  

});

function saveOficioLista() {
    if (validaOficio()) {
        bootbox.confirm("¿Desea grabar el oficio?", function (res) {
            if (res) {

                var counta = $("#gridVerOficios").data("kendoGrid").dataSource.view().length;

                var KDPFECHA_OFICIO = $("#FECHA_OFICIO").data("kendoDatePicker");
                var FECHA_OFICIO = new Date(1999, 1, 1);
                FECHA_OFICIO = KDPFECHA_OFICIO.value();

                var KDPFECHA_INSPECCION = $("#FECHA_INSPECCION").data("kendoDatePicker");
                var FECHA_INSPECCION = new Date(1999, 1, 1);
                FECHA_INSPECCION = KDPFECHA_INSPECCION.value();

                //Datos Discrepancia
                var dataOficios = {
                    XID_OFICIO_MEDICO: $("#XID_OFICIO_MEDICO").val(),
                    NUMERO_OFICIO: $("#NUMERO_OFICIO").val(),
                    XID_ACRONIMO: $("#XID_ACRONIMO").val(),
                    XID_CONTACTO: $("#XID_CONTACTO").val(),
                    FECHA_INSPECCION: FECHA_INSPECCION,
                    FECHA_OFICIO: FECHA_OFICIO,
                    CONSIDERACION_1: $("#CONSIDERACION_1").val(),
                    CONSIDERACION_2: $("#CONSIDERACION_2").val(),
                    CONCLUSION_1: $("#CONCLUSION_1").val(),
                    CONCLUSION_2: $("#CONCLUSION_2").val(),
                    CONCLUSION_3: $("#CONCLUSION_3").val(),
                    SIGLAS_OFICIO: $("#SIGLAS_OFICIO").val(),
                    XID_INSPECCION_MEDICO: $("#XID_INSPECCION_MEDICO").val(),
                    XID_FIRMA_OFICIO: $("#XID_FIRMA_OFICIO option:selected").val(),
                    DIRECCION: $("#DIRECCION_OFICIO").val(),
                    XID_CARGO_FIRMA: $("#XID_CARGO_FIRMA option:selected").val()
                }
                
                var lOficios = $("#ID_OFICIO_REF").data('kendoMultiSelect');
                var objDataReiterativoajax = [];
                $.each(lOficios.value(), function (index, value) {
                    var oDataOficio = {
                        ID_OFICIO_REFERENCIA: value
                    }
                    objDataReiterativoajax.push(oDataOficio);
                });

                
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/OficioMedico/SaveOficio',
                    type: 'POST',
                    data: JSON.stringify({
                        Oficios: dataOficios,
                        ListOficios: objDataReiterativoajax,                   
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.rpta) {
                            errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                            desbloqObject();
                        } else {
                            ConsultaDiscrepancia();
                            $('#gridVerOficios').data('kendoGrid').dataSource.read();
                            $("#gridVerOficios").data("kendoGrid").refresh();
                            
                            LimpiarOficio();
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

function LimpiarOficio() {
    $("#XID_OFICIO_MEDICO").val('');
    $("#NUMERO_OFICIO").val('0');
    $("#ID_OFICIO_REF").data("kendoMultiSelect").value('');
    $("#XID_ACRONIMO").data("kendoComboBox").value('');
    $("#XID_CONTACTO").data("kendoComboBox").value('');
    $("#XID_FIRMA_OFICIO").data("kendoComboBox").value('');
    $("#XID_CARGO_FIRMA").data("kendoComboBox").value('');
}

function validaOficio() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var FechaOficio = isDate($("#FECHA_OFICIO").val());

    //if ($("#NUMERO_OFICIO").val().trim() == "") {
    //    flg = false;
    //    objData.push({ "NUMERO_OFICIO": [{ ErrorMessage: "Debe ingresar el número oficio" }] })
    //}
    if ($("#SIGLAS_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "SIGLAS_OFICIO": [{ ErrorMessage: "Debe ingresar la sigla del oficio" }] })
    }
    if (FechaOficio == false) {
        flg = false;
        $("#FECHA_OFICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_OFICIO": [{ ErrorMessage: "Debe ingresar una Fecha Oficio Valida" }] })
    }
    if ($("#XID_ACRONIMO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_ACRONIMO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ACRONIMO": [{ ErrorMessage: "Debe seleccionar un titulo" }] })
    }
    if ($("#XID_CONTACTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_CONTACTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CONTACTO": [{ ErrorMessage: "Debe seleccionar un contacto" }] })
    }
    if ($("#DIRECCION_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "DIRECCION_OFICIO": [{ ErrorMessage: "Debe ingresar la direccion" }] })
    }
    if ($("#CONSIDERACION_1").val().trim() == "") {
        flg = false;
        objData.push({ "CONSIDERACION_1": [{ ErrorMessage: "Debe ingresar la primera consideración" }] })
    }
    if ($("#CONSIDERACION_2").val().trim() == "") {
        flg = false;
        objData.push({ "CONSIDERACION_2": [{ ErrorMessage: "Debe ingresar la segunda consideración" }] })
    }
    if ($("#XID_FIRMA_OFICIO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_FIRMA_OFICIO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FIRMA_OFICIO": [{ ErrorMessage: "Debe seleccionar a la persona que firmará el oficio " }] })
    }
    if ($("#XID_CARGO_FIRMA").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_CARGO_FIRMA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CARGO_FIRMA": [{ ErrorMessage: "Debe seleccionar el cargo" }] })
    }

    if (flg) {
        $("#divErrorOficio").hide();
    }
    else {
        $("#divErrorOficio").html('<strong>No se puede grabar</strong><ul id="ulListaErrorOficio"></ul>');
        errorAddJS("divErrorOficio", "ulListaErrorOficio", objData)
    }

    return flg;

}

function loadOficio() {

    $("#gridVerOficios").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/OficioMedico/ListarVerOficios",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objInspeccion: $("#XID_INSPECCION_MEDICO").val(), objCT: $("#ID_COORDINACION_TECNICA").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_GENM_VER_OFICIOS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_OFICIO_MEDICO: { type: "string" },
                    XID_INSPECCION_MEDICO: { type: "string" },
                    NUMERO_OFICIO_COMPLETO: { type: "string" },
                    XFECHA_OFICIO: { type: "string" },
                    NUMERO_OFICIO_REFERENCIA: { type: "string" },
                    FLG_VALIDA_OFI: { type: "number" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridVerOficios").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        //selectable: true,
        //height: 400,
        columns: [
            {
                field: "XID_OFICIO_MEDICO",
                title: "ID_OFICIO_MEDICO",
                hidden: true
            }, {
                field: "XID_INSPECCION_MEDICO",
                title: "ID_INSPECCION_MEDICO",
                hidden: true
            }, {
                field: "NUMERO_OFICIO_COMPLETO",
                title: "Nº OFICIO",
                width: 170
            }, {
                field: "XFECHA_OFICIO",
                title: "FECHA OFICIO",
                width: 170
            }, {
                field: "NUMERO_OFICIO_REFERENCIA",
                title: "Nº OFICIO REFERENCIA",
                width: 170
            }, {
                field: "FLG_VALIDA_OFI",
                title: "FLG_VALIDA_OFI",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "#if (FLG_VALIDA_OFI == 0) {# <a class='btn btn-primary btn-xs k-grid-EditarOficio' data-toggle='tooltip' data-placement='bottom' title='Editar Oficio'><span class='glyphicon glyphicon-pencil'></span></a> #} # " +
                            "#if (FLG_VALIDA_OFI == 0) {# <a class='btn btn-primary btn-xs k-grid-ValidarOficio' data-toggle='tooltip' data-placement='bottom' title='Validar Oficio'><span class='glyphicon glyphicon-ok'></span></a> #} # " +
                            "<a class='btn btn-primary btn-xs k-grid-DescargarOficio' data-toggle='tooltip' data-placement='bottom' title='Descargar Oficio'><span class='glyphicon glyphicon-download-alt'></span></a> " +
                            "</div>",
                width: 50
            }]
    }).data("kendoGrid");

}