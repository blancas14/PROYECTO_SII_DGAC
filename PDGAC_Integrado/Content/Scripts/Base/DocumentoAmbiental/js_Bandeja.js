$(document).ready(function () {
    
    $("#txtPersonaJuridica").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    cargarGrid();

    $("#btnVerFormato").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            if (itemDatadetalle.ID_TIPO_FORMATO_AMBIENTAL == 1)
            {
                var urlx = '/DocumentoAmbiental/IndexOne';
            }
            else
            {
                var urlx = '/DocumentoAmbiental/IndexTwo';
            }            

            var url = urlx + '?Index=' + itemDatadetalle.XID_DOCUMENTO_AMBIENTAL;

            bloquoteObject();

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#btnRegFormatoAbreviado").click(function () {
        
        bloquoteObject();
        window.location = "/DocumentoAmbiental/IndexOne";
            
    });

    $("#btnRegFormatoAmpliado").click(function () {

        bloquoteObject();
        window.location = "/DocumentoAmbiental/IndexTwo";

    });

    $("#btnBuscar").click(function () {
        cargarGrid();
    });

    
});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/DocumentoAmbiental/ListaFormato",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Persona_Juridica: $('#txtPersonaJuridica').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_DOCUMENTO_AMBIENTAL: { type: "string" },
                    ID_TIPO_FORMATO_AMBIENTAL: { type: "string" },
                    DESC_FORMATO: { type: "string" },
                    DESC_PERSONA_JURIDICA: { type: "string" },
                    CODIGO: { type: "string" },
                    DESC_AERODROMO: { type: "string" },
                    NUMERO_GEN: { type: "string" },
                    DESC_FECHA_REG: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_DOCUMENTO_AMBIENTAL",
                title: "XID_DOCUMENTO_AMBIENTAL",
                hidden: true
            }, {
                field: "ID_TIPO_FORMATO_AMBIENTAL",
                title: "ID_TIPO_FORMATO_AMBIENTAL",
                hidden: true
            }, {
                field: "DESC_PERSONA_JURIDICA",
                title: "EMPRESA ",
                flex: 1
            }, {
                field: "DESC_FORMATO",
                title: "FORMATO",
                flex: 1
            }, {
                field: "DESC_AERODROMO",
                title: "AERODROMO",
                flex: 1
            }, {
                field: "NUMERO_GEN",
                title: "NUMERO GENERADO",
                width: 170
            }, {
                field: "DESC_FECHA_REG",
                title: "FECHA REG.",
                width: 120
            }
        ]
    }).data("kendoGrid");

}

