;(function($, window, document, undefined) {
  window.method = null;

  $(document).ready(function() {
    
    var numVersion = "1.0";  // es la del algoritmo  1. era SHA3 , 2. es SHA256
    var version = "DGAC SHA calculator v" + numVersion;
    $('#version').text("Version " + numVersion + ".0"); // los ultimos numeros son la version de la parte de gestión
    
    
    var input = $('#input');
            
    var dropzone = $('#droppable-zone');
    var dropzone2 = $('#droppable-zone2');
    var option = $('[data-option]');
    var seleccion = $('#seleccion');
    var resultados = $('#resultados');
    var contResultados = $('#contResultados');
    var NuevoCalculo = $('#NuevoCalculo');

	

	var indexOperation = 0;

	resultados.hide(); 
	StartLanguage();
				         
    function autoUpdate() {
      contResultados.empty();
      execute();
    }

    NuevoCalculo.bind('click', function (e){
    	location.reload(true);
    	//seleccion.show();
       	//resultados.hide();     
       	//input.val('');  	
    });
    

    if(dropzone.length > 0) {
      var dropzonetext = $('#droppable-zone-text');

      $(document.body).bind('dragover drop', function(e) {
        e.preventDefault();
        return false;
      });

      if(!window.FileReader) {
        dropzonetext.text(mensajes.browserUnsuported );
        $('input').attr('disabled', true);
        return;
      }

      dropzone.bind('dragover', function() {
        dropzone.addClass('hover');
      });
      dropzone2.bind('dragover', function() {
        dropzone2.addClass('hover');
      });


      dropzone.bind('dragleave', function() {
        dropzone.removeClass('hover');
      });
      dropzone2.bind('dragleave', function() {
        dropzone2.removeClass('hover');
      });

      dropzone.bind('drop', function(e) {
        dropzone.removeClass('hover');
        files = e.originalEvent.dataTransfer.files;
        
        autoUpdate();
      });
      dropzone2.bind('drop', function(e) {
        dropzone2.removeClass('hover');
        files = e.originalEvent.dataTransfer.files;
        
        autoUpdate();
      });
      

      input.bind('change', function() {
        files = input[0].files;        
        autoUpdate();
      });

      var files;
      var CRCtoCheck = 0;
      execute = function() {
        
        // dado el fichero lo leee y genera su *.sha correspondiente y lo pone para descargar en la UI
       GenCRCFunction = function (event) {
          try {
            console.log(event.target.result);
            console.log(method);
            
            var progressCallback = function(percentaje) { 
            	console.log("CRC: " + percentaje);
            	if (percentaje < 100) {				        	
					($("#CRC" + event.target.indexOperation )[0]).textContent = percentaje + '%';
				    ($("#CRC" + event.target.indexOperation )[0]).style.width = percentaje + '%';				    
				    }
            	}
            
            var finCallback = function(CRC) {
            	         
	            // ya tengo el CRC, progress bar completo y oculto
	            ($("#CRC" + event.target.indexOperation )[0]).style.width = '100%';
				($("#CRC" + event.target.indexOperation )[0]).textContent = '100%';
				
				setTimeout("document.getElementById('progress_barCRC" + event.target.indexOperation + "').className='small';", 1000);            	
            	
            	if (event.target.Operacion == "SalvaCRCFunction"){
            		salvaCRC(  event.target.pProgress, event.target.fileReaded.name , CRC)	
            		            		            		
            	}            	
            	else if(event.target.Operacion =="CheckCRCFunction") {
            		            		
            		// ahora leo el fichero de CRC
            		readerCheckCRC = new FileReader();
        			readerCheckCRC.onload = CheckCRCFunction;
					readerCheckCRC.CRCtoCheck = CRC;
           			readerCheckCRC.fileReaded = event.target.fileReaded;
           			readerCheckCRC.dondeResultados = event.target.pProgress;
           			readerCheckCRC.readAsText(event.target.compareAgainst);
            		
            	}
	
            	
            }	
            	            
            // este es quien calcula el SHA realmente
            method(event.target.result, progressCallback, finCallback);
            				               
            
          } catch(e) {
          	var p = document.createElement('p');
          	$(p).addClass("Rerror");
            $(p).appendTo(event.target.pProgress);
            $(p).text( e );
          }
        };
        
        // dado el fichero lo leee y compara con un CRC dado y lo pone en resultados en la UI
        CheckCRCFunction = function (event) {
          try {
            console.log(event.target.result);
            console.log(method);
            var CRC = event.target.CRCtoCheck;
            
            
            
            
            var CRCtoCheckCRC = event.target.result.split("\r\n")[4]; 
            	
            var bHasHeader = true;
            var warningsMSG = "";
            var warningsMSG2 = "";
            
            if (CRCtoCheckCRC == null) {
            	// si no tiene cuatro lineas cojo lo de la primera, y doy un warning de que el fichero no tiene cabecera
            	warningsMSG2 = mensajes.Noheader 
            	CRCtoCheckCRC = event.target.result.split("\r\n")[0];
            	bHasHeader = false;  	
            }                      
	        
	        if (CRC == CRCtoCheckCRC )
	        {               	
	           	if (bHasHeader) 
	           	{
	           		
	           		if (event.target.result.split("\r\n")[2].substring(15) != event.target.fileReaded.name) {            		
	          			warningsMSG = mensajes.OtherName 
		           	}
		            
		            //fecha de ultima modificacion 
		           	/*  esta comprobacion da problemas si se envia el fichero por correo ya que deja la fecha en la que se guarda el adjunto
		           	if (event.target.result.split("\r\n")[3].substring(12) < event.target.fileReaded.lastModifiedDate.toISOString() ) {            		
		           		if (warningsMSG != "")
		           			warningsMSG += ",";
		           			warningsMSG += mensajes.OtherDate 	
		    	       	}
		    	    */	
		            // version que genero el programa
		            if (event.target.result.split("\r\n")[0] != version ) {
		            	if (warningsMSG != "")
		           			warningsMSG += ",";
		           			warningsMSG += mensajes.diffSHAfileversion 	
		    	       	}	
		            										
	            }
	            	
	            	
	            var p = document.createElement('p');
	            $(p).addClass("Rbien");
	            	
	            if (warningsMSG != ""){
	            	warningsMSG = mensajes.alertas + warningsMSG + ")";
	            	$(p).addClass("Ralerta");
	            	}  
				if (warningsMSG2 != ""){
	            	warningsMSG += " (" + warningsMSG2 + ")";	            		
	            	}  	            	    	
	            	    	           	
	            $(p).appendTo(event.target.dondeResultados);
	            $(p).text( event.target.fileReaded.name + mensajes.SHAOK + warningsMSG );
					            	            
	        }else {
	        	var p = document.createElement('p');
	            $(p).addClass("Rerror");
	            $(p).appendTo(event.target.dondeResultados);
	            $(p).text( event.target.fileReaded.name + mensajes.SHAerror );	            		  
	        }
            	
            	
        
            
                        
            
                        
          } catch(e) {
          	var p = document.createElement('p');
          	$(p).addClass("Rerror");
            $(p).appendTo(event.target.dondeResultados);
            $(p).text( e );
          }
        };
        
                
                
        indexOperation = 0;
        
        // meto en un array los indices de los ficheros en la coleccion files
        var arrayIndexFiles = new Array();
        for (var i=0; i<files.length; i++)
        	arrayIndexFiles.push(i);
        
        // miro los ficheros que han llegado y actuo en consecuencia	
        // como files no puedo ir quitando elementos, uso un array de index que si puedo ir quitando lo que ya he usado
        while(arrayIndexFiles.length > 0) {
        	
	       	// siempre empiezo por el primero de la lista
	       	var toMach = files[arrayIndexFiles[0]];
	       	// quito del array el fichero con el que trabajo	        	
	       	arrayIndexFiles.splice(0,1)
	       	
	       	var fileCRC = "";
	       	var fileData = "";
	       	
	       	// miro si es CRC o no	        	
	       	var patt = /.sha$/g;
	    	var result = patt.test(toMach.name);        	        	
	       	if (result) {
	       		fileCRC = toMach;
	       		// es CRC, busco si file
	       		for (var i=0; i<arrayIndexFiles.length; i++) {
	       			if (toMach.name.substring(0, toMach.name.length - 4) == files[arrayIndexFiles[i]].name ) {
	       				// lo he encontrado, e i son los datos	        				
	       				fileData = files[arrayIndexFiles[i]];
	       				// y lo quito de la lista
	       				arrayIndexFiles.splice(i,1)       	
	       				break;
	       			}        			        		
	       		}        		
	       	}
	       	else {
	       		fileData = toMach;
	       		// es file, busco su CRC
	       		for (var i=0; i<arrayIndexFiles.length; i++) {
	       			if (toMach.name == files[arrayIndexFiles[i]].name.substring(0, files[arrayIndexFiles[i]].name.length - 4) ) {
	       				// lo he encontrado, e i es el fichero de CRC
	       				fileCRC = files[arrayIndexFiles[i]];
	       				// y lo quito de la lista
	       				arrayIndexFiles.splice(i,1)       				
	       				break;        				
	       			}        			        		
	       		}        		
	       	}
	       	
	       	indexOperation++;
	       	
	       	if(fileData == "") {
				// solo me han pasado CRC, pongo un warning
				var p = document.createElement('p');
				$(p).addClass("Rerror");
           		$(p).appendTo(contResultados);
           		$(p).text( fileCRC.name + ": No ha cargado el fichero de datos asiciado a este SHA" );
        	
        	}
        	else {
        		
        		readerGenCRC = new FileReader();
		       	readerGenCRC.onerror = function(event){
	        		alert('Error: '+ event.target.error.message);
				    console.log(event.target.error.message);
	        		};
	        	readerGenCRC.onloadend = function(event) {
				    if (readerGenCRC.error) {
				    	alert('Error: '+ event.target.error.message);
				    	console.log(event.target.error.message);
				    	}
				    };
				readerGenCRC.onprogress = function(event) {
	      			
	      			// lo hago aqui y no en el onloadstart por que sino FireFox por algun motivo falla
					if(! $("#leer" + event.target.indexOperation )[0]) {
						var p = document.createElement('p');		          	
					    $(p).text( event.target.mensaje + mensajes.SHA + event.target.fileReaded.name  );
					    $(p).appendTo(contResultados);
					    if (event.target.fileReaded.size > 500000000) {
					    	$("</br><span class= 'progress_bar'>" + mensajes.bigfile + "</span>").appendTo(p);				            	
					        }
					    $("<div class= 'progress_bar' id='progress_barleer" + event.target.indexOperation + "' class='loading'>" + mensajes.reading + "<div id='leer" + event.target.indexOperation +  "' class='percent'>0%</div></div>").appendTo(p);
					    $("<div class= 'progress_bar' id='progress_barCRC" + event.target.indexOperation + "' class='loading'>" + mensajes.generando  + "<div id='CRC" + event.target.indexOperation +  "' class='percent'>0%</div></div>").appendTo(p);
					    event.target.pProgress = p;						   		
					  	}	
	      			
	      			// evt is an ProgressEvent.
					if (event.lengthComputable) {
					  	var percentLoaded = Math.round((event.loaded / event.total) * 100);
					   	// Increase the progress bar length.
					   	if (percentLoaded < 100) {
					   							   							   							   						       
					      	($("#leer" + event.target.indexOperation )[0]).textContent = percentLoaded + '%';
					      	($("#leer" + event.target.indexOperation )[0]).style.width = percentLoaded + '%';
					   		}
					 	//console.log('percentLoaded: ' + percentLoaded);
					  	}
	      				
					};	
				readerGenCRC.indexOperation = indexOperation; 
				readerGenCRC.onload = function(event) {
						// Ensure that the progress bar displays 100% at the end.
					    ($("#leer" + event.target.indexOperation )[0]).style.width = '100%';
					    ($("#leer" + event.target.indexOperation )[0]).textContent = '100%';
					    setTimeout("document.getElementById('progress_barleer" + event.target.indexOperation + "').className='small';", 1000);
					    				   		   
					    GenCRCFunction(event);	
					   
					    };  
				
		       	
		       	
				// No encuentro un CRC, entiendo que lo quiere generar	        	
	        	if (fileCRC == "") {	        		        		        		        	        
	        		readerGenCRC.Operacion = "SalvaCRCFunction";        		        					    			
					readerGenCRC.mensaje = mensajes.gen;      	
	        	}        	
	        	else {	        		
	        		readerGenCRC.Operacion = "CheckCRCFunction";   		        					    			
					readerGenCRC.mensaje = mensajes.check;
					readerGenCRC.compareAgainst = fileCRC;
					readerGenCRC.fileReaded = fileData;   					            										
	        	}
	        	readerGenCRC.fileReaded = fileData;
	        	//TODO: con ficheros grandes se come toda la memoria enseguida. Ver http://stackoverflow.com/questions/7137760/is-it-possible-to-clean-memory-after-filereader
	        	// para cargar poco a poco, se podria generar el CRC tambien poco a poco, pero entonces hay que ver como modificar la libreria que usamos....
	        	// para un futuro      		      	
	       		readerGenCRC.readAsArrayBuffer(fileData);	         	        	
        	}

       	}
       	
       	seleccion.hide();
       	resultados.show();
        	

        
      };
      
      salvaCRC = function(donde, filename, CRC) {
      	
      	var f = new Date();
      	
      	var contenido = version + "\r\n"
      	contenido += "SHA256\r\n"
      	contenido += "Generado para: " + filename + "\r\n"
      	contenido += "Generado el " + f.toISOString()  + "\r\n"
      	contenido += CRC
      	
      	filename += ".sha";
      	
      	//ahora salvo, es distinto según el navegador
		if (window.navigator.appName == "Microsoft Internet Explorer") {
			if (document.execCommand) {
				var oWin = window.open("about:blank", "_blank");				
				oWin.document.write(contenido);
				oWin.document.close();
				oWin.document.save="text";
				oWin.document.charset="UTF-8";
				var success = oWin.document.execCommand('SaveAs', true, filename);
				oWin.close();
			}
		}
		else {
			var MIME_TYPE = "text/plain";
			var bb = new Blob([contenido], {type: MIME_TYPE});

			//var p = document.createElement('p');
          
          	//$(p).appendTo(contResultados);
						
			var a = document.createElement('a');
			$(a).appendTo(donde);
			
			var f = new Date();
			a.download = filename;
			a.href = window.URL.createObjectURL(bb);
			a.textContent = mensajes.descargar + filename;
			a.dataset.downloadurl = [MIME_TYPE, a.download, a.href].join(':');
			a.draggable = true; // Don't really need, but good practice.
						
		}
      	
      	
      	
      }
      
    }

    $('#execute').click(execute);
  });
})(jQuery, window, document);
