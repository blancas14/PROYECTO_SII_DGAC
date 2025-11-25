$(document).ready(function () {
    $(window).load(function () {

        const today = new Date();
        const day = String(today.getDate()).padStart(2, '0');
        const month = String(today.getMonth() + 1).padStart(2, '0'); // Los meses comienzan desde 0
        const year = today.getFullYear();

        const fechaActual = `${day}/${month}/${year}`;
      
         
        $("#txtFechaRegInicio").kendoDatePicker();

        $("#txtFechaRegFin").kendoDatePicker();
          
        $("#T_Genm_Actividad").css("width", "100%").kendoComboBox({
            placeholder: "[TODOS]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#T_Genm_Estado").css("width", "100%").kendoComboBox({
            placeholder: "[TODOS]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#T_Genm_Inspector").css("width", "100%").kendoComboBox({
            placeholder: "[TODOS]",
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

        $("#T_Genm_Compania").css("width", "100%").kendoComboBox({
            placeholder: "[TODOS]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#T_Genm_Coordinador_Tecnico").css("width", "100%").kendoComboBox({
            placeholder: "[TODOS]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#T_Genm_Tipo_Inspeccion").css("width", "100%").kendoComboBox({
            placeholder: "[TODOS]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#btnBuscar").click(function () {
            CargarGridOrdenInspeccion();

        });

        $("#txtFechaRegInicio").val(fechaActual);
        $("#txtFechaRegFin").val(fechaActual);

        $("#btnLimpiar").click(function () {

            $("#txtFechaRegInicio").val(fechaActual);
            $("#txtFechaRegFin").val(fechaActual);
            $("#T_Genm_Actividad").data("kendoComboBox").value('');
            $("#T_Genm_Inspector").data("kendoComboBox").value('');
            $("#T_Genm_Compania").data("kendoComboBox").value('');
            $("#T_Genm_Estado").data("kendoComboBox").value('');
            $("#T_Genm_Coordinador_Tecnico").data("kendoComboBox").value('');
            $("#T_Genm_Tipo_Inspeccion").data("kendoComboBox").value('');
            CargarGridOrdenInspeccion();
        });

        $("#addNewOrdenInspeccion").click(function () {
            AgregarOrdenInspeccion();
        });

        $("#cargaHistoricaOrdenInspeccion").click(function () {
            cargaHistoricaOrdenInspeccion();
        });        

        CargarGridOrdenInspeccion();

        $("#gridOrdenInspeccion").on("click", ".k-grid-RptRemove", function (e) {
            e.preventDefault();
            var grid = $("#gridOrdenInspeccion").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

            bootbox.confirm("¿Esta seguro que desea eliminar la orden de inspeccion: <b>" + dataItem.XCORRELATIVO + "</b>?", function (res) {
                if (res) {

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/OrdenInspeccion/DeleteOrdenInspeccion?Index=' + dataItem.XID_ORDEN_INSPECCION,
                        type: 'POST',
                        data: JSON.stringify({ XID_ORDEN_INSPECCION: dataItem.XID_ORDEN_INSPECCION }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            
                            if (!data.rpta) {
                       
                            } else {
                                $("#contenedor").modal('hide');
                                CargarGridOrdenInspeccion();
                                bootbox.alert("Se elimino con éxito la orden de inspección");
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

        $("#gridOrdenInspeccion").on("click", ".k-grid-RptDownload", function (e) {
            e.preventDefault();
            var grid = $("#gridOrdenInspeccion").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            window.open('/OrdenInspeccion/PrintOrdenInspeccion?Index=' + dataItem.XID_ORDEN_INSPECCION, '_blank');
             
        });

        $("#gridOrdenInspeccion").on("click", ".k-grid-RptEdit", function (e) {

            
            e.preventDefault();
            var grid = $("#gridOrdenInspeccion").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
             
            var url = '/OrdenInspeccion/GetOrdenInspeccionEdit?Index=' + dataItem.XID_ORDEN_INSPECCION;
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

                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                    desbloqObject();

                }
            });


        });
    });
     

});
function CargarGridOrdenInspeccion() {

     
    if ($("#txtFechaRegInicio").val() && $("#txtFechaRegFin").val() && $("#txtFechaRegFin").val() < $("#txtFechaRegInicio").val()) {
        return bootbox.alert("La fecha fin no puede ser menor a la fecha inicio.");
    }

    $("#gridOrdenInspeccion").html('');
    var T_GEND_ORDEN_INSPECCION = {
        XFECHAREGINICIO: $("#txtFechaRegInicio").val(),
        XFECHAREGFIN: $("#txtFechaRegFin").val(),
        XTIPO_ACTIVIDAD: $("#T_Genm_Actividad").data("kendoComboBox").text(),
        XINSPECTOR: $("#T_Genm_Inspector").data("kendoComboBox").text(),
        XCOMPANIA: $("#T_Genm_Compania").data("kendoComboBox").text(),
        XESTADO: $("#T_Genm_Estado").data("kendoComboBox").text(),
        XCOORDINADOR_TECNICO: $("#T_Genm_Coordinador_Tecnico").data("kendoComboBox").text(),
        XTIPOINSPECCION: $("#T_Genm_Tipo_Inspeccion").data("kendoComboBox").text()
    }

  
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/OrdenInspeccion/ListarOrdenInspeccion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) { 
                return JSON.stringify({
                    objOrdenInspeccion: T_GEND_ORDEN_INSPECCION,
                    page: options.page, pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_ORDEN_INSPECCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ORDEN_INSPECCION: { type: "string" },
                    XCORRELATIVO: { type: "string" },
                    XFECHAREGISTRO: { type: "string" },
                    XTIPO_ACTIVIDAD: { type: "string" },
                    XINSPECTOR: { type: "string" },
                    XCOORDINACION_TECNICA: { type: "string" },
                    XCOORDINADOR_TECNICO: { type: "string" },
                    XDIRECTOR: { type: "string" },
                    XDIRECCION: { type: "string" },
                    XEVALUADO: { type: "string" },
                    XCOMPANIA: { type: "string" },
                    XMOTIVO: { type: "string" },
                    XFECHAINICIO: { type: "string" },
                    XFECHAFIN: { type: "string" },
                    XLUGAR: { type: "string" },
                    XCOMPROBANTE: { type: "string" },
                    XMONEDA: { type: "string" },
                    XVIATICO: { type: "decimal" },
                    XPSJTERRESTRE: { type: "decimal" },
                    XPSJAEREO: { type: "decimal" },
                    XMOVILIDAD: { type: "decimal" },
                    XESTADO: { type: "string" },
                    XCNTDIAS: { type: "string" }, 
                    XTIPOINSPECCION: { type: "string" } 
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });
     
     
    var grid = $("#gridOrdenInspeccion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 600,
        columns: [
            

            {
                title: "<div align=center><strong>ACCIONES</strong></div>",
                template: "<div align=center> " +
                    "<a class='btn btn-success btn-xm k-grid-RptEdit' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='glyphicon glyphicon-edit'></span></a>" + "&nbsp;" +
                    "<a class='btn btn-default btn-xm k-grid-RptDownload' data-toggle='tooltip' data-placement='bottom' title='Descargar'><span class='glyphicon glyphicon-download'></span></a>" + "&nbsp;" +
                    "<a class='btn btn-danger btn-xm k-grid-RptRemove' data-toggle='tooltip' data-placement='bottom' title='Eliminar'><span class='glyphicon glyphicon-trash'></span></a>" +
                    "</div>",
                width: "200px"
            },
            { field: "XID_ORDEN_INSPECCION", title: "<div align=center><strong>ORDEN INSP</strong></div>", width: "120px", hidden: true },
            { field: "XCORRELATIVO", title: "<div align=center><strong>CORRELATIVO</strong></div>", width: "125px" },
            { field: "XFECHAREGISTRO", title: "<div align=center><strong>FEC REGISTRO</strong></div>", width: "120px" },
            { field: "XTIPO_ACTIVIDAD", title: "<div align=center><strong>ACTIVIDAD</strong></div>", width: "120px" },
            { field: "XINSPECTOR", title: "<div align=center><strong>INSPECTOR</strong></div>", width: "250px" },
            { field: "XCOORDINACION_TECNICA", title: "<div align=center><strong>COORDINACIÓN TÉCNICA</strong></div>", width: "250px" },
            { field: "XCOORDINADOR_TECNICO", title: "<div align=center><strong>COORDINADOR TÉCNICO</strong></div>", width: "250px" }, 
            { field: "XDIRECTOR", title: "<div align=center><strong>DIRECTOR</strong></div>", width: "250px" }, 
            { field: "XDIRECCION", title: "<div align=center><strong>DIRECCIÓN</strong></div>", width: "250px" }, 
            { field: "XEVALUADO", title: "<div align=center><strong>EVALUADO</strong></div>", width: "200px" },
            { field: "XCOMPANIA", title: "<div align=center><strong>COMPANÍA</strong></div>", width: "250px" },
            { field: "XMOTIVO", title: "<div align=center><strong>MOTIVO</strong></div>", width: "200px" },
            { field: "XFECHAINICIO", title: "<div align=center><strong>FEC INICIO</strong></div>", width: "100px" },
            { field: "XFECHAFIN", title: "<div align=center><strong>FEC FIN</strong></div>", width: "100px" },
            { field: "XCNTDIAS", title: "<div align=center><strong>CANT DÍAS</strong></div>", width: "100px" },
            { field: "XLUGAR", title: "<div align=center><strong>LUGAR</strong></div>", width: "200px" },
            { field: "XCOMPROBANTE", title: "<div align=center><strong>COMPROBANTE PAGO</strong></div>", width: "200px" },
            { field: "XMONEDA", title: "<div align=center><strong>MONEDA</strong></div>", width: "100px" },
            { field: "XVIATICO", title: "<div align=center><strong>VIÁTICO</strong></div>", width: "100px", format: "{0:n2}" },
            { field: "XPSJTERRESTRE", title: "<div align=center><strong>PSJ TERRESTRE</strong></div>", width: "130px", format: "{0:n2}" },
            { field: "XPSJAEREO", title: "<div align=center><strong>PSJ AÉREO</strong></div>", width: "100px", format: "{0:n2}" },
            { field: "XMOVILIDAD", title: "<div align=center><strong>MOVILIDAD</strong></div>", width: "100px", format: "{0:n2}" }, 
            { field: "XESTADO", title: "<div align=center><strong>ESTADO</strong></div>", width: "150px" },
            { field: "XTIPOINSPECCION", title: "<div align=center><strong>TIPO INSPECCIÓN</strong></div>", width: "150px" }
        ]
        
    });

}
function AgregarOrdenInspeccion() { 

    var url = '/OrdenInspeccion/GetOrdenInspeccionNew';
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

            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
            desbloqObject(); 

        }
    });
     

}
function cargaHistoricaOrdenInspeccion() {
     
    var url = '/OrdenInspeccion/CargaHistoricaOrdenInspeccion';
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

            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
            desbloqObject();

        }
    });

     
}





 