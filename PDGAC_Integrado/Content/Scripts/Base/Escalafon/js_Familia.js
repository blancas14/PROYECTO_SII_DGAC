var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            {
                title: "",
                template: "# if (FLG_RESPONSABLE == true) {# <div align='center'><span title='Designado como contacto responsable' class='fa fa-medkit fa-2x'></span></div> # } else {# <span class=''></span> #} #",
                width: 70
            },
            { field: "XID_PERSONA_PARENTESCO", title: "XID_PERSONA_PARENTESCO", hidden: true },
            { field: "XID_TIPO_PARENTESCO", title: "XID_TIPO_PARENTESCO", hidden: true },
            { field: "XID_CONOCIDO_PARENTESCO", title: "XID_CONOCIDO_PARENTESCO", hidden: true },
            { field: "XPERSONANATURAL", title: "XPERSONANATURAL", hidden: true },
            { field: "XID_TRABAJADOR", title: "XID_TRABAJADOR", hidden: true },

            { field: "APE_PATERNO", title: "APE. PATERNO", width: "170px" },
            { field: "APE_MATERNO", title: "APE. MATERNO", width: "170px" },
            { field: "NOMBRE", title: "NOMBRE", width: "220px" },
            { field: "DESC_PARENTESCO", title: "PARENTESCO", width: "130px" },
            { field: "DESC_GENERO", title: "GENERO", width: "150px" },
            { field: "STR_FEC_NACIMIENTO", title: "F. NACIMIENTO", width: "140px" },
            /*
            { field: "XID_PERSONA_NATURAL", title: "XID_PERSONA_NATURAL", hidden: true },
            { field: "LOGIN", title: "XID_TRABAJADOR", hidden: true },
            {
                field: "ARCHIVO_FOTO", width: "70px", title: "FOTO",
                template: '<div align="center"><img class="customer-photo" src="data:image/png;base64,#:ARCHIVO_FOTO#" width="75px;"  /></div>'
            },
            */
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<button data-url='/Escalafon/ParentescoFamilia?XID_PERSONA_PARENTESCO=#:XID_PERSONA_PARENTESCO# &XID_PERSONA_NATURAL=#:XPERSONANATURAL#&XID_TRABAJADOR=#:XID_TRABAJADOR#&XID_CONOCIDO_PARENTESCO=#:XID_CONOCIDO_PARENTESCO#' class='btn btn-primary btn-xs modalMTC'  title='Editar Datos'><span class='fa fa-edit' /> </button>" +
                            "</div>",
                width: 100
            }
            
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Escalafon/ListarFamiliar",
                        type: "GET",
                        data: function () {
                            return {
                                XPERSONANATURAL: $('#XPERSONANATURAL').val(),
                                XID_TRABAJADOR: $('#XID_TRABAJADOR').val()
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
            /*
            pageable: {
                pageSize: 10
            }
            */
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



$(function (e) {

    if (getUrlParameter('success') == '1') {
        addKendoMessage("success", "successTemplate", "SII-DGAC", "Se procesaron sus cambios exitosamente");
    }

    $("#tabs a").on("click", function (e) {
        e.preventDefault();
        var url = $(this).attr('data-url');
        $(location).attr("href", url);
    });

    ajaxGrid.Initialize();


    function getUrlParameter(name) {
        var url = window.location.href;
        name = name.replace(/[\[\]]/g, "\\$&");
        var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
            results = regex.exec(url);
        if (!results) return null;
        if (!results[2]) return '';
        return decodeURIComponent(results[2].replace(/\+/g, " "));
    }
});