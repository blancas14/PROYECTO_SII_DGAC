$(document).ready(function () {
    gridPlanVigilanciaAnual();
    $("#btnDetallePlanVigilanciaAnual").click(function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridPlanVigilanciaAnual").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            actionRequestGet(url, "Index=" + itemData.XID_PLAN_VIGILANCIA_DS);
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });
    $("#btnPlanificacionPlanVigilanciaAnual").click(function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridPlanVigilanciaAnual").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            actionRequestGet(url, "XID_PLAN_VIGILANCIA_DS=" + itemData.XID_PLAN_VIGILANCIA_DS)
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });
    $("#btnRegistroInspeccion").click(function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridPlanVigilanciaAnual").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            actionRequestGet(url, "Index=" + itemData.XID_PLAN_VIGILANCIA_DS)
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });

    $("#XID_GIRO").kendoComboBox({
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
                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null)
                {
                    bloquoteObject();

                    var url = "/PlanVigilanciaDetalleMes/ComboPersonaJuridicaAerodromo?XGIRO=" + this.value();
                    $.getJSON(url, function (data) {

                        var multiSelect = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                        multiSelect.setDataSource([]);
                        multiSelect.value([]);

                        var multiSelect = $("#XID_AERODROMO").data("kendoComboBox");
                        multiSelect.setDataSource([]);
                        multiSelect.value([]);

                        var multiSelect = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                        multiSelect.setDataSource([]);
                        multiSelect.value([]);

                        var options = [];
                        $.each(data.T_GENM_PERSONA_JURIDICA, function (i, item) {
                            options.push({
                                value: item.XPERSONAJURIDICA,
                                text: item.RAZON_SOCIAL
                            });
                        });
                        var multiSelect = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                        multiSelect.setDataSource(options);
                        multiSelect.value([]);

                        
                        
                        desbloqObject();
                    });


                }
                else
                {
                    var multiSelect = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                    multiSelect.setDataSource([]);
                    multiSelect.value([]);

                    var multiSelect = $("#XID_AERODROMO").data("kendoComboBox");
                    multiSelect.setDataSource([]);
                    multiSelect.value([]);

                    var multiSelect = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                    multiSelect.setDataSource([]);
                    multiSelect.value([]);
                }
            }
        }
    });

    $("#XID_PERSONA_JURIDICA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        filter: "contains",
        dataTextField: "text",
        dataValueField: "value",
        change: function (e) {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() != null)
                {
                    bloquoteObject();
                    var url = "/PlanVigilanciaDetalleMes/DetalleCertificacionCoordinadorAerodromo?XEMPRESA=" + this.value();
                    $.getJSON(url, function (data) {
                        var options = [];

                        var multiSelect = $("#XID_AERODROMO").data("kendoComboBox");
                        multiSelect.setDataSource([]);
                        multiSelect.value([]);

                        var multiSelect = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                        multiSelect.setDataSource([]);
                        multiSelect.value([]);

                        
                        $.each(data.l_T_Mae_Aerodromo, function (i, item) {
                            options.push({
                                value: item.XAERODROMO,
                                text: item.DESCRIPCION
                            });
                        });

                        var multiSelect = $("#XID_AERODROMO").data("kendoComboBox");
                        multiSelect.setDataSource(options);
                        multiSelect.value([]);

                        desbloqObject();
                    });

                }
                else {
                    
                    var multiSelect = $("#XID_AERODROMO").data("kendoComboBox");
                    multiSelect.setDataSource([]);
                    multiSelect.value([]);

                    var multiSelect = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                    multiSelect.setDataSource([]);
                    multiSelect.value([]);
                }
            }

        }
    });

    $("#XID_AERODROMO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        filter: "contains",
        dataTextField: "text",
        dataValueField: "value",
        change: function (e) {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#XID_AERODROMO").data("kendoComboBox").value()) != "" && $("#XID_AERODROMO").data("kendoComboBox").value() != null)
                {

                    $.ajax({
                        datatype: 'json',
                        url: '/Inspeccion/CargarTipoInspeccion',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XID_GIRO: $.trim($("#XID_GIRO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_MAE_TIPO_INSPECCION = data.l_MAE_TIPO_INSPECCION;

                                var lTipoInspeccion = [];
                                var multiselectInsp = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                                multiselectInsp.setDataSource(lTipoInspeccion);
                                multiselectInsp.value([]);

                                lTipoInspeccion.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_MAE_TIPO_INSPECCION, function (index, value) {
                                    var oTipoInspeccion = {
                                        value: value.ID_TIPO_INSPECCION,
                                        text: value.DESCRIPCION
                                    }
                                    lTipoInspeccion.push(oTipoInspeccion);
                                });
                                var multiselect = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                                multiselect.setDataSource(lTipoInspeccion);
                                multiselect.value([]);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else
                {
                    var multiSelect = $("#ID_TIPO_INSPECCION").data("kendoComboBox");
                    multiSelect.setDataSource([]);
                    multiSelect.value([]);
                }
            }

        }
    });

    $("#ID_TIPO_INSPECCION").kendoComboBox({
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
                if ($.trim($("#ID_MES").data("kendoComboBox").value()) != "" && $("#ID_MES").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/Inspeccion/ValidarLista',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            In_Id_Tipo_Inspeccion: $.trim($("#ID_TIPO_INSPECCION").data("kendoComboBox").value()),
                            In_Id_Mes: $.trim($("#ID_MES").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                $("#txtvalidalv").val(data.resultado);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    $("#txtvalidalv").val('0');
                }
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
            } else {
                if ($.trim($("#ID_TIPO_INSPECCION").data("kendoComboBox").value()) != "" && $("#ID_TIPO_INSPECCION").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/Inspeccion/ValidarLista',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            In_Id_Tipo_Inspeccion: $.trim($("#ID_TIPO_INSPECCION").data("kendoComboBox").value()),
                            In_Id_Mes: $.trim($("#ID_MES").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                $("#txtvalidalv").val(data.resultado);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    $("#txtvalidalv").val('0');
                }
            }
        }
    });

    $("#btnRegInspNoProg").click(function () {
        fn_RegInspNoProg();
    });

});
function gridPlanVigilanciaAnual() {
    $("#gridPlanVigilanciaAnual").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PlanVigilanciaAnualAir/ConsultaPlanVigilanciaAnual",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                //string txtMatricula, string txtSerie, string XESTADO, int page = 0, int pageSize = 10
                return JSON.stringify({ page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_Genm_PlanVigilancia_DS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PLAN_VIGILANCIA_DS: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    XFLG_ESTADO: { type: "string" },
                    DESCRIPCION_ANO: { type: "string" },
                    DESCRIPCION_ESTADO: { type: "string" },
                    FECHA_LIMITE_MODIFICACION: { type: "date" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridPlanVigilanciaAnual").kendoGrid({
        dataSource: dataSource,
        dataBound: onDataBound,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_PLAN_VIGILANCIA_DS",
                hidden: true
            }, {
                field: "DESCRIPCION_ANO",
                title: "AÑO",
                flex: 1
            }, {
                field: "FECHA_LIMITE_MODIFICACION",
                title: "FECHA LIMITE",
                template: '#= kendo.toString(FECHA_LIMITE_MODIFICACION, "dd/MM/yyyy" ) #',
                flex: 1
            }, {
                field: "DESCRIPCION_ESTADO",
                title: "ESTADO",
                flex: 1
            }, {
                field: "XFLG_ESTADO",
                title: "ESTADO",
                flex: 1
            }]
    }).data("kendoGrid");

}


function onDataBound(e) {
    var Id_Anio = $("#Id_Anio_PA").val();
    console.log(Id_Anio);

    var grid = e.sender;
    console.log(grid);

    $.each(grid.tbody.find('tr'), function () {
        var model = grid.dataItem(this);
        if (model.DESCRIPCION_ANO == Id_Anio) {
            grid.select(this);
        }
    });

}

function fn_RegInspNoProg() {

    if (validaRegInspNoProg()) {
        
        var flgs = $("#txtvalidalv").val();

        if (flgs == "1") {

            var Index = "/InspeccionListaDSA/IndexNoProgAerodromo?"
            Index += "&In_Persona_Juridica=" + $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value();
            Index += "&In_Giro=" + $("#XID_GIRO").data("kendoComboBox").value();
            Index += "&In_Tipo_Inspeccion=" + $("#ID_TIPO_INSPECCION").data("kendoComboBox").value();
            Index += "&In_Mes=" + $("#ID_MES").data("kendoComboBox").value();
            Index += "&In_Aerodromo=" + $("#XID_AERODROMO").data("kendoComboBox").value();

            bloquoteObject();
            window.location = Index;

        } else {

            var T_GENM_PLAN_VIGI_ANUAL_DS = {
                XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                XID_GIRO: $("#XID_GIRO").val(),
                ID_TIPO_INSPECCION: $("#ID_TIPO_INSPECCION").val(),
                ID_MES: $("#ID_MES").val(),
                XAERODROMO: $("#XID_AERODROMO").val()
            }

            $.ajax({
                dataType: "json",
                contentType: "application/json",
                url: "/InspeccionListaDSA/GetInspNoProgAga",
                type: 'POST',
                data: JSON.stringify({ objPlanVigi: T_GENM_PLAN_VIGI_ANUAL_DS }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {


                    $.ajax({
                        url: "/Inspeccion/InspeccionNoProgramada",
                        data: {
                            XID_PERSONA_JURIDICA: data.XID_PERSONA_JURIDICA,
                            XID_PLAN_VIGILANCIA_DS: data.XID_PLAN_VIGILANCIA_DS,
                            XID_ANO: data.XID_ANO,
                            ID_MES: data.ID_MES,
                            XID_DIRECCION_COORDINACION: data.XID_DIRECCION_COORDINACION,
                            DESC_ANO: data.DESC_ANO,
                            XID_AERODROMO: data.XID_AERODROMO,
                            XID_HELIPUERTO: data.XID_HELIPUERTO,
                            XID_GIRO: data.XID_GIRO
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            desbloqObject();

                            $(".seccionModal").html(data);
                            $(".contenedor").modal('show');

                        }
                    });



                }
            });

        }

    }
}

function validaRegInspNoProg() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar una empresa" }] })
    }

    if ($("#XID_GIRO").data("kendoComboBox").value() == null || $("#XID_GIRO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_GIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_GIRO": [{ ErrorMessage: "Debe seleccionar un giro" }] })
    }

    if ($("#XID_AERODROMO").data("kendoComboBox").value() == null || $("#XID_AERODROMO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_AERODROMO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_AERODROMO": [{ ErrorMessage: "Debe seleccionar un aerodromo" }] })
    }

    if ($("#ID_TIPO_INSPECCION").data("kendoComboBox").value() == null || $("#ID_TIPO_INSPECCION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_INSPECCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_INSPECCION": [{ ErrorMessage: "Debe seleccionar un tipo de inspección" }] })
    }

    if ($("#ID_MES").data("kendoComboBox").value() == null || $("#ID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES": [{ ErrorMessage: "Debe seleccionar un mes" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;

}