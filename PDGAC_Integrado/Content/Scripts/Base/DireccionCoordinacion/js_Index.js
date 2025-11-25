$(document).ready(function () {
    $(window).load(function () {
    });

    $("#ID_DIRECCION_MTC").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_DIRECCION_MTC",
        filter: "contains",
        placeholder:"[SELECCIONE]",
        select: function (e) {

           

            var dataItem = this.dataItem(e.item.index());
                $.ajax({
                    dataType: "json",
                    url: "/DireccionCoordinacion/ComboCoordinacionTecnicas",
                    data: {
                    ID_DIRECCION_MTC: dataItem.ID_DIRECCION_MTC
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
                    var select = $("#ID_COORDINACION_TECNICA").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }
             });
        },
        change: function (e) {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            CargaDireccionCoordinaciones();
        }
    });

    $("#ID_COORDINACION_TECNICA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_COORDINACION_TECNICA",
        placeholder: "[SELECCIONE]",
        filter: "contains",
        change: function (e) {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            CargaDireccionCoordinaciones();
        }
    });

    CargaDireccionCoordinaciones();

    $("#btnLimpiar").click(function () {
        $("#ID_DIRECCION_MTC").data("kendoComboBox").value('');
        $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value('');
        CargaDireccionCoordinaciones();
    });


    $("#addUpdateEspecialidad").click(function () {

        var dataDetalle = $("#gridDireccionCoordinacion").data("kendoGrid");
        var itemData = dataDetalle.dataItem(dataDetalle.select());
        if (itemData != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemData.XID_DIRECCION_COORDINACION;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    
    $("#addPrograma").click(function () {

        var dataDetalle = $("#gridDireccionCoordinacion").data("kendoGrid");
        var itemData = dataDetalle.dataItem(dataDetalle.select());
        if (itemData != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemData.XID_DIRECCION_COORDINACION;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $("#addJefatura").click(function () {

        var dataDetalle = $("#gridDireccionCoordinacion").data("kendoGrid");
        var itemData = dataDetalle.dataItem(dataDetalle.select());
        if (itemData != undefined) {
            var url = $(this).attr('data-url') + '?Index=' + itemData.XID_DIRECCION_COORDINACION;
            $(location).attr("href", url);
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });


    $("#gridDireccionCoordinacion").on("click", ".k-grid-RptDetaill", function (e) {
        e.preventDefault();
        var grid = $("#gridDireccionCoordinacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        var url = "/DireccionCoordinacion/DetallePrograma?Index=" + dataItem.XID_DIRECCION_COORDINACION;
        
        $(location).attr("href", url);
    });

});

function CargaDireccionCoordinaciones() {

    $("#gridDireccionCoordinacion").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/DireccionCoordinacion/Listar_Dir_Coord",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    XID_DIRECCION_MTC: $("#ID_DIRECCION_MTC").data("kendoComboBox").value(),
                    XID_COORDINACION: $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GEND_DIRECCION_COORDINACION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_DIRECCION_COORDINACION: { type: "string" },
                    DES_DIRECCION: { type: "string" },
                    DES_COORDINACION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridDireccionCoordinacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_DIRECCION_COORDINACION",
                title: "ID_DIRECCION_COORDINACION",
                hidden: true
            }, {
                field: "DES_DIRECCION",
                title: "DIRECCIÓN",
                width: 250
            }, {
                field: "DES_COORDINACION",
                title: "COORDINACIÓN",
                width: 350
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "<div align=center> " +
                          "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #"+
                          "</div>",
                width: 70
            }, {
                title: "ESPECIALIDADES <br> ASOCIADAS?",
                template: "<div align=center> " +
                          //"# if (COUNT_ESPECIALIDAD == true) {# <span class='fa fa-users' title='PRESENTA ESPECIALIDADES'></span> #} # &nbsp;" +
                          "# if (COUNT_ESPECIALIDAD == true) {# <span title='PRESENTA ESPECIALIDADES'>SI</span> #} " +
                          "else {# <span title='PRESENTA ESPECIALIDADES'>NO</span> #} # &nbsp;" +
                          "</div>",
                width: 70
            }, {
                title: "VER <br> PROGRAMA",
                template: "<div align=center> " +
                          "# if (COUNT_PROGRAMA == true) {# <a class='btn btn-primary btn-xs k-grid-RptDetaill' data-toggle='tooltip' data-placement='bottom' title='VER DETALLE DEL PROGRAMA'><span class='fa fa-search'></span>&nbsp;<span class='fa fa-list-alt'></span></a># }# " +
                          "</div>",
                width: 70
            },]
    }).data("kendoGrid");

};