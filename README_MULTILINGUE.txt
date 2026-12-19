REDSCOPE IP SCANNER ADVANCED - v2.2.0.1 MULTILINGUE
====================================================

FUENTES COMPLETOS - v2.2.0.1 (VALIDACION PENDIENTE)
Autor, creador y propietario: DavidYork (@DavidYork-es)

1. FINALIDAD
   Evolucion multilingue de RedScope v2.1.0.3, compilada con VB.NET
   Windows Forms y .NET Framework 4.8. El objetivo sigue siendo distribuir
   un unico RedScope.exe sin instalador, sin recursos satelite y sin Registro.

2. IDIOMAS
   ES espanol, CA catala, EN English, FR francais, DE Deutsch,
   IT italiano, PT portugues.
   Se detecta el idioma de interfaz de Windows al iniciar. Si no existe
   traduccion, el predeterminado es ingles.
   En la cabecera azul, pulse ES / CA / EN / FR / DE / IT / PT.
   El cambio es inmediato y solo dura esta sesion. No se guarda la seleccion.

3. ESTRUCTURA
   RedScope/Languages.vb contiene el catalogo interno de textos con
   identificadores estables; Lang.T("codigo", parametros) los resuelve.
   Ninguna traduccion se carga de disco ni requiere conexion a Internet.
   Los cambios de idioma no afectan al motor del escaner ni a los sockets.

4. COMPILACION
   Abrir RedScope.sln en Visual Studio 2026 con .NET Framework 4.8
   Developer/Targeting Pack instalado, configuracion Release / Any CPU.
   Tambien puede ejecutarse COMPILAR_RELEASE.cmd desde la raiz.
   Salida: RedScope\bin\Release\RedScope.exe
   El PC destino necesita .NET Framework 4.8. El EXE no esta firmado.
   Los archivos de la solucion son solo para desarrollo; distribuya
   UNICAMENTE RedScope.exe para cumplir la portabilidad prevista.

5. COMPATIBILIDAD
   No se ha alterado el esquema de datos ni los identificadores internos.
   Se conservan encabezados y valores tecnicos CSV de v2.1.0.3 en espanol.
   Los comentarios siguen en memoria, como en la version anterior.
   La consulta de IP publica permanece voluntaria y usa HTTPS solo cuando
   el usuario abre o actualiza ese formulario.

6. LISTA DE PRUEBAS EN WINDOWS (OBLIGATORIA ANTES DE PUBLICAR)
   [ ] Compilar sin errores ni referencias externas adicionales.
   [ ] Ejecutar en Windows 10/11 sin elevacion ni instalacion.
   [ ] Comprobar los siete idiomas en resolucion minima 1020x560.
   [ ] Verificar cabecera: no solapar titulo, iniciales, IP PUBLICA, Ayuda.
   [ ] Abrir y cerrar redes locales, puertos, IP publica y About.
   [ ] Ejecutar escaneo con ICMP y TCP, comprobar pausa/reanudacion/F5/F6.
   [ ] Cambiar idioma con escaneo en curso, sin cancelar ni perder filas.
   [ ] Filtrar, ordenar, editar comentarios, mostrar sin respuesta y exportar.
   [ ] Comprobar CSV exportado antes y despues de cambiar el idioma.
   [ ] Reabrir la app: seleccion manual NO persistida.
   [ ] Comprobar que no se han generado carpetas ni configuraciones.
   [ ] Verificar Windows SmartScreen/AV; continua sin firma digital.

7. ALCANCE DE ESTA ENTREGA
   Codigo y estructura revisados estaticamente. No se ha compilado ni probado
   Windows Forms en el entorno de elaboracion; no se garantiza hasta pruebas
   de compilacion y funcionamiento en el PC del desarrollador.
   Version en rama de desarrollo: pendiente de fusion y publicacion binaria.

8. CORRECCION v2.2.0.1
   Se elimina una asignacion AutoSize=True repetida en el inicializador
   del subtitulo de LocalNetworksForm. Se mantiene AutoSize=False para
   utilizar el ancho y alto fijos del texto multilingue.
   No se han alterado los componentes de comunicaciones ni las traducciones.
   La compilacion Windows sigue pendiente de validar en el PC del autor.
