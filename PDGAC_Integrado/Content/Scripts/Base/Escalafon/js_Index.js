var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_TRABAJADOR", title: "XID_TRABAJADOR", hidden: true },
            { field: "XID_PERSONA_NATURAL", title: "XID_PERSONA_NATURAL", hidden: true },
            { field: "LOGIN", title: "XID_TRABAJADOR", hidden: true },
            {
                field: "ARCHIVO_FOTO", width: "70px", title: "FOTO",
                template: '<div align="center"><img class="customer-photo" src="data:image/png;base64,#:ARCHIVO_FOTO#" width="75px;"  /></div>'
            },
            { field: "NOMBRE_COMPLETO", title: "NOMBRE", width: "250px" },
            { field: "DIRECCION_MTC", title: "DIRECCIÓN", width: "250px"},
            { field: "COORDINACION_TECNICA", title: "COORDINACIÓN", width: "300px" },
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a href='/Escalafon/General?XID_PERSONA_NATURAL= #:XID_PERSONA_NATURAL# &XID_TRABAJADOR= #:XID_TRABAJADOR#' class='btn btn-primary btn-sm k-grid-Editar' data-toggle='tooltip' data-placement='bottom' title='Visualizar Datos'><span class='fa fa-search fa-x'></span> </a> " +
                            "<a  data-url='/Escalafon/DownloadEscalafon?XID_TRABAJADOR= #:XID_TRABAJADOR#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Ver Curriculum'><span class='fa fa-print fa-x'></span> </a> " +
                            "</div>",
                width: 100
            }

        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Escalafon/ListarTrabajador",
                        type: "GET",
                        data: function () {
                            return {
                                NOMBRE_COMPLETO: $('#NOMBRE_COMPLETO').val(),
                                ESTADO_TRABAJADOR: $("#XID_ESTADO_TRABAJADOR").data("kendoComboBox").value(),
                                XID_DIRECCION_MTC: $("#XDIRECCIONMTC").data("kendoComboBox").value(),
                                XID_COORDINACION_TECNICA: $("#XCORDINACION_TECNICA").data("kendoComboBox").value(),
                                XID_CONDICION_LABORAL: $("#XID_CONDICION_LABORAL").data("kendoComboBox").value(),
                                XID_TIPO_CONTRATO: $.trim($("#XID_TIPO_CONTRATO").data("kendoMultiSelect").value().join())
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

    $("#BusquedaPersonal").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#toolbar").on("click", "#btnRegistrarPersonal", function (e) {
        e.preventDefault();
        var url = $(this).attr('data-url');
        $(location).attr("href", url);
    });

    /*
    $("#toolbar").on("click", "#btnTarjetaTurno", function (e) {
        e.preventDefault();
        $.ajax({
            url: "@Url.Action("TarjetaTurno", "AsistenciaDemo")",
            beforeSend: function () {
                bloquoteObject();
            },
        success: function (data) {
            desbloqObject();
            $(".seccionModal").html(data);
            $(".contenedor").modal('show');
        }
        });
    });

    $("#toolbar").on("click", "#btnAsignacionVacaciones", function (e) {
        e.preventDefault();
        $.ajax({
            url: "@Url.Action("AsignacionVacaciones", "AsistenciaDemo")",
            beforeSend: function () {
                bloquoteObject();
            },
        success: function (data) {
            desbloqObject();
            $(".seccionModal").html(data);
            $(".contenedor").modal('show');
        }
        });
    });
    */


    $("#XID_ESTADO_TRABAJADOR").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_ESTADO_TRABAJADOR",
        filter: "contains",
        placeholder: "SELECCIONE",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

        }
    });

    $("#XCORDINACION_TECNICA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_COORDINACION_TECNICA",
        filter: "contains",
        placeholder: "SELECCIONE",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

        }
    });

    $("#XDIRECCIONMTC").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_DIRECCION_MTC",
        filter: "contains",
        placeholder:"SELECCIONE",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                $.ajax({
                    dataType: "json",
                    url: "/Trabajador/ComboCoordinacionTecnicas",
                    data: {
                        ID_DIRECCION_MTC: this.value()
                    },
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        var options = [{
                            ID_COORDINACION_TECNICA: "",
                            DESCRIPCION: ""
                        }];
                        $.each(data.T_GENM_COORDINACION_TECNICAS, function (i, item) {
                            var option = {
                                ID_COORDINACION_TECNICA: item.ID_COORDINACION_TECNICA,
                                DESCRIPCION: item.DESCRIPCION
                            }
                            options.push(option)
                        });
                        var select = $("#XCORDINACION_TECNICA").data("kendoComboBox");
                        select.setDataSource(options);
                        select.value([]);

                        desbloqObject();
                }
            });
        }
    }
    });
    /*
    $("#XID_TIPO_CONTRATO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_CONTRATO",
        filter: "contains",
        placeholder: "SELECCIONE",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

        }
    });
    */

    $("#XID_TIPO_CONTRATO").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($("#XID_TIPO_CONTRATO").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
        }
    });

    $("#XID_CONDICION_LABORAL").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CONDICION_LABORAL",
        filter: "contains",
        placeholder: "SELECCIONE",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/Escalafon/CargarTipoContrato',
                    type: 'POST',
                    data: JSON.stringify({ XID_CONDICION_LABORAL: cmb.value() }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        var cant = data.l_T_MAE_TIPO_CONTRATO.length;
                        var lObjeto = [];
                        var multiselect = $("#XID_TIPO_CONTRATO").data("kendoMultiSelect");
                        multiselect.setDataSource(lObjeto);
                        multiselect.value([]);

                        if (cant > 0) {
                            lObjeto.push({
                                value: 0,
                                text: "TODOS"
                            });

                            $.each(data.l_T_MAE_TIPO_CONTRATO, function (index, value) {
                                var Objeto = {
                                    value: value.XID_TIPO_CONTRATO,
                                    text: value.DESCRIPCION
                                }
                                lObjeto.push(Objeto);
                            });
                            var multiselect = $("#XID_TIPO_CONTRATO").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                        }

                        desbloqObject();
                    }
                });
            }
        }
    });

   
    ajaxGrid.Initialize();


    $("#btnRefresh").click(function () {

        $("#NOMBRE_COMPLETO").val('');
        $("#XID_ESTADO_TRABAJADOR").data("kendoComboBox").value('');
        $("#XDIRECCIONMTC").data("kendoComboBox").value('');
        
        var options = [{
            ID_COORDINACION_TECNICA: "",
            DESCRIPCION: ""
        }];
        var select = $("#XCORDINACION_TECNICA").data("kendoComboBox");
        select.setDataSource(options);
        select.value([]);
        
        $("#XID_CONDICION_LABORAL").data("kendoComboBox").value('');

        var lObjeto = [];
        var multiselect = $("#XID_TIPO_CONTRATO").data("kendoMultiSelect");
        multiselect.setDataSource(lObjeto);
        multiselect.value([]);

        ajaxGrid.Refresh();

        $("#NOMBRE_COMPLETO").focus();
    });


});