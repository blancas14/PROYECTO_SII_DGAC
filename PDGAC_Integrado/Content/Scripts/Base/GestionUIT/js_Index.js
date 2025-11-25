$(document).ready(function () {
    $(window).load(function () {

        $("#l_T_Mae_Anio").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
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


        cargarGridGestionUIT();

        $("#btnBuscarAnio").click(function () {
            cargarGridGestionUIT();

        });

        $("#btnLimpiarAnio").click(function () {
            $("#l_T_Mae_Anio").data("kendoComboBox").value("");
            $("#l_T_Mae_Anio").data("kendoComboBox").text("");
            $("#l_T_Mae_Anio").data("kendoComboBox").setDataSource();

            CargaAnios();
            
        });



        $("#addNewGestionUIT").click(function () {

            var url = $(this).attr('data-url');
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

        });

        $("#addModifyGestionUIT").click(function () {


            var dataDetalleGestionUIT = $("#gridGestionUIT").data("kendoGrid");
            var itemDataGestionUIT = dataDetalleGestionUIT.dataItem(dataDetalleGestionUIT.select());
            if (itemDataGestionUIT != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataGestionUIT.XID_ANO;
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


    });
});

function cargarGridGestionUIT() {

    $("#gridGestionUIT").html('');

    var str_anio=$('#l_T_Mae_Anio').val();

    console.log(str_anio);

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/GestionUIT/ListarGestionUIT",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: str_anio, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_UIT",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_UIT: { type: "string" },
                    XID_ANO: { type: "string" },
                    DESC_ANIO: { type: "string" },
                    NOMBRE_ANIO: { type: "string" },
                    MONTO_UIT: { type: "decimal" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridGestionUIT").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_UIT",
                title: "ID_UIT",
                hidden: true
            }, {
                field: "XID_ANO",
                title: "ID_ANO",
                hidden: true
            }, {
                field: "DESC_ANIO",
                title: "<div align=center><strong>AÑO</strong></div>",
                width: 150,
                template: "<div align='center'>#=DESC_ANIO#</div>"
            }, {
                field: "NOMBRE_ANIO",
                title: "<div align=center><strong>NOMBRE DEL AÑO</strong></div>",
                flex: 1
            }, {
                field: "MONTO_UIT",
                title: "<div align=center><strong>UIT S/.</strong></div>",
                width: 150,
                template: "<div align='center'>#=MONTO_UIT#</div>"
            }, {
                field: "FLG_ESTADO",
                title: "<div align=center><strong>ACTIVO</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}


function CargaAnios() {
    $.ajax({
        datatype: 'json',
        url: '/GestionUIT/GetAniosUIT',
        type: 'POST',
        contentType: "application/json",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            var l_T_MAE_ANO = data.l_T_MAE_ANO;

            $("#l_T_Mae_Anio").data("kendoComboBox").value("");
            $("#l_T_Mae_Anio").data("kendoComboBox").text("");
            $("#l_T_Mae_Anio").data("kendoComboBox").setDataSource();

                var lObjeto = [];
                lObjeto.push({
                    value: "",
                    text: "[SELECCIONE]"
                });
                $.each(l_T_MAE_ANO, function (index, value) {
                    var Objeto = {
                        value: value.XANO,
                        text: value.DESCRIPCION
                    }
                    lObjeto.push(Objeto);
                });
                var multiselect = $("#l_T_Mae_Anio").data("kendoComboBox");
                multiselect.setDataSource(lObjeto);
            
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

    cargarGridGestionUIT();

}