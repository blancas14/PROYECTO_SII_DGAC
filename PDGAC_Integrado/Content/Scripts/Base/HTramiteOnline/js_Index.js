var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "ARCHIVO_FOTO", title: "<div style='text-align:center;'><strong>FOTO</strong></div>", width: "100px", template: '<img class="customer-photo" src="/Upload/foto_percard?img=#:ARCHIVO_FOTO#" width="100%"/>' },
            { field: "PERSONAL_AERONAUTICO", title: "<div style='text-align:center;'><strong>PERSONAL AERONAUTICO</strong></div>", width: "250px", template: '#:PERSONAL_AERONAUTICO#</br> <strong>#:TIPO_DOCUMENTO#</strong>: #:NUMERO_DOCUMENTO#' },
            { field: "TIPO_DOCUMENTO", title: "<div style='text-align:center;'><strong>TIPO DOCUMENTO</strong></div>", hidden: true },
            { field: "NUMERO_DOCUMENTO", title: "<div style='text-align:center;'><strong>Nº DOCUMENTO</strong></div>", hidden: true },
            { field: "NRO_LICENCIA", width: "110px", title: "<div style='text-align:center;'><strong>Nº LICENCIA</strong></div>", width: "100px" },
            { field: "CODIGO_TRIBUTO", width: "180px", title: "<div style='text-align:center;'><strong>TIPO LICENCIA</strong></div>", width: "200px" },
            { field: "DESCRIPCION_PAGO", width: "180px", title: "<div style='text-align:center;'><strong>TIPO TRAMITE</strong></div>", width: "130px" },
            { field: "FEC_TRAMITE", width: "180px", title: "<div style='text-align:center;'><strong>F. TRAMITE</strong></div>", width: "120px" },
            { field: "LOGIN_ATENCION", width: "120px", title: "<div style='text-align:center;'><strong>ENCARGADO</strong></div>", width: "80px" },
            { field: "FEC_ATENCION", width: "180px", title: "<div style='text-align:center;'><strong>F. ATENCION</strong></div>", width: "120px" }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/HTramiteOnline/ListarHTramitePagoOnline",
                        type: "GET",
                        data: function () {
                            return {
                                PERSONAL_AERONAUTICO: $('#PERSONAL_AERONAUTICO').val(),
                                NUMERO_DOCUMENTO: $('#NUMERO_DOCUMENTO').val(),
                                RANGO_FECHA: $('#RANGO_FECHA').val(),
                                FLG_ALL_RANGE: $('#FLG_ALL_RANGE').is(':checked') == true ? true : false,
                                XID_TIPO_TRAMITE_ONLINE: $('#XID_TIPO_TRAMITE_ONLINE').data("kendoComboBox").value(),
                                XID_TIPO_LICENCIA: $('#XID_TIPO_LICENCIA').data("kendoComboBox").value()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL"
                },
                requestStart: function () {
                    if (!total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!total) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            columns: columnOptions,
            selectable: 'simple',
            pageable: {
                pageSize: 10
            }
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;

        total = records.total();

        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();

$(function () {

    $('[data-toggle="popover"]').popover();

    $("#XID_TIPO_TRAMITE_ONLINE").css("width", "100%").kendoComboBox({
        placeholder: "TODOS",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_TIPO_TRAMITE_ONLINE").data("kendoComboBox").value()) != "" && $("#XID_TIPO_TRAMITE_ONLINE").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/HTramiteOnline/SelectLicencia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            objOption: $('#XID_TIPO_TRAMITE_ONLINE').data("kendoComboBox").value()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_MAE_TIPO_LICENCIA = data.l_MAE_TIPO_LICENCIA;
                                $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
                                $("#XID_TIPO_LICENCIA").data("kendoComboBox").text("");
                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_MAE_TIPO_LICENCIA, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_TIPO_LICENCIA,
                                        text: value.DESCRIPCION_ESPANOL
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#XID_TIPO_LICENCIA").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }

                else {
                    var lObjeto = [];
                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").text("");
                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").setDataSource(lObjeto);
                }
            }
        }
    });

    $("#XID_TIPO_LICENCIA").css("width", "100%").kendoComboBox({
        placeholder: "TODOS",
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


    ajaxGrid.Initialize();

    $("#BusquedaConceptoPagoOnline").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });


    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        $('#PERSONAL_AERONAUTICO').val("");
        $('#NUMERO_DOCUMENTO').val("");

        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").text("");

        var lObjeto = [];
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").text("");
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").setDataSource(lObjeto);

        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#FLG_ALL_RANGE").click(function () {
        if ($("#FLG_ALL_RANGE").is(':checked')) {
            $("#RANGO_FECHA").prop('disabled', true);
        }
        else {
            $("#RANGO_FECHA").prop('disabled', false);
        }
    });

    $("#btnExportAtenciones").click(function () {
        var url = $(this).attr("data-url") + '?';
        var NOMBRE_COMPLETO = $("#PERSONAL_AERONAUTICO").val();
        var NUMERO_DOCUMENTO = $("#NUMERO_DOCUMENTO").val();
        var XID_TIPO_TRAMITE_ONLINE = $("#XID_TIPO_TRAMITE_ONLINE").data("kendoComboBox").value();
        var XID_TIPO_LICENCIA = $("#XID_TIPO_LICENCIA").data("kendoComboBox").value();
        var RANGO_FECHA = $("#RANGO_FECHA").val();
        var flg_all_Range = $('#FLG_ALL_RANGE').is(':checked') == true ? true : false;

        url += "NRO_DOCUMENTO=" + NUMERO_DOCUMENTO;
        url += "&NOMBRE_COMPLETO=" + NOMBRE_COMPLETO;
        url += "&XID_TIPO_TRAMITE_ONLINE=" + XID_TIPO_TRAMITE_ONLINE;
        url += "&XID_TIPO_LICENCIA=" + XID_TIPO_LICENCIA;
        url += "&RANGO_FECHA=" + RANGO_FECHA;
        url += "&flg_all_Range=" + flg_all_Range;

        //console.log(url);
        //bootbox.alert(url);
        window.open(url);
        
    });

    

});