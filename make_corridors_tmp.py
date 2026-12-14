from reportlab.pdfgen import canvas
from reportlab.lib.units import mm
from reportlab.lib.pagesizes import A3, landscape
from reportlab.lib.colors import Color
import pypdfium2 as pdfium
out=r'C:\Users\wilfr\Documents\HTL_GameDev_Workshop\Corridor_Prototyping_A3.pdf'
W,H=landscape(A3); c=canvas.Canvas(out,pagesize=(W,H))
pages=[('STRAIGHTS AND BENDS', [('Short straight',[(0,0),(8,0),(8,4),(0,4)]),('Medium straight',[(0,0),(14,0),(14,4),(0,4)]),('Long straight',[(0,0),(20,0),(20,4),(0,4)]),('Right-angle bend',[(0,0),(4,0),(4,8),(12,8),(12,12),(0,12)]),('Wide bend',[(0,0),(6,0),(6,7),(15,7),(15,13),(0,13)]),('Angled bend',[(0,0),(4,0),(4,5),(12,13),(9,16),(0,7)])]),('JUNCTIONS', [('T-junction',[(0,8),(7,8),(7,0),(11,0),(11,8),(18,8),(18,12),(0,12)]),('Crossroads',[(7,0),(11,0),(11,5),(18,5),(18,9),(11,9),(11,14),(7,14),(7,9),(0,9),(0,5),(7,5)]),('Offset junction',[(0,0),(8,0),(8,5),(18,5),(18,9),(12,9),(12,14),(8,14),(8,9),(4,9),(4,4),(0,4)]),('Y-junction',[(7,0),(11,0),(11,5),(17,11),(14,14),(9,9),(4,14),(1,11),(7,5)]),('Four-way angled',[(0,3),(3,0),(9,6),(15,0),(18,3),(12,9),(16,13),(13,16),(9,12),(5,16),(2,13),(6,9)]),('Three-way fork',[(0,0),(4,0),(4,5),(10,5),(10,0),(14,0),(14,5),(18,5),(18,9),(14,9),(14,14),(10,14),(10,9),(4,9),(4,14),(0,14)])]),('CONNECTORS AND SPECIALS', [('Dogleg',[(0,0),(9,0),(9,5),(17,5),(17,9),(5,9),(5,4),(0,4)]),('Double bend',[(0,0),(8,0),(8,5),(14,5),(14,10),(19,10),(19,14),(10,14),(10,9),(4,9),(4,4),(0,4)]),('Narrow to wide',[(0,4),(8,4),(12,1),(18,1),(18,11),(12,11),(8,8),(0,8)]),('Dead end',[(0,0),(14,0),(14,8),(0,8)]),('Side branch',[(0,0),(18,0),(18,4),(11,4),(11,11),(7,11),(7,4),(0,4)]),('Choke point',[(0,2),(6,2),(8,4),(12,4),(14,2),(19,2),(19,10),(14,10),(12,8),(8,8),(6,10),(0,10)])])]
for p,(title,items) in enumerate(pages,1):
 c.setFillColorRGB(.08,.12,.17); c.setFont('Helvetica-Bold',18); c.drawString(12*mm,H-16*mm,'LEVEL DESIGN / CORRIDOR KIT')
 c.setFont('Helvetica-Bold',11); c.drawRightString(W-12*mm,H-15*mm,title)
 c.setFont('Helvetica',8); c.setFillColorRGB(.3,.34,.38); c.drawString(12*mm,H-23*mm,'CUT ALONG THE DARK OUTLINE  |  Draw doors wherever you need them  |  1 grid square = 5 mm = 1 game unit (suggested: 1 m)')
 c.setStrokeColorRGB(.76,.79,.81); c.line(12*mm,H-27*mm,W-12*mm,H-27*mm)
 for i,(name,poly) in enumerate(items):
  col=i%3; row=i//3; left=(12+col*132)*mm; top=H-(35+row*119)*mm
  c.setFillColorRGB(.18,.22,.26); c.setFont('Helvetica-Bold',9); c.drawString(left,top,name.upper())
  width=max(x for x,y in poly); height=max(y for x,y in poly); cell=5*mm
  ox=left+(110*mm-width*cell)/2; oy=top-9*mm-((78*mm-height*cell)/2)-height*cell
  path=c.beginPath(); path.moveTo(ox+poly[0][0]*cell,oy+poly[0][1]*cell)
  for x,y in poly[1:]: path.lineTo(ox+x*cell,oy+y*cell)
  path.close(); c.saveState(); c.clipPath(path,stroke=0,fill=0); c.setStrokeColorRGB(.84,.86,.87); c.setLineWidth(.3)
  for x in range(width+1): c.line(ox+x*cell,oy,ox+x*cell,oy+height*cell)
  for y in range(height+1): c.line(ox,oy+y*cell,ox+width*cell,oy+y*cell)
  c.restoreState(); c.setStrokeColorRGB(.07,.1,.13); c.setLineWidth(1.35); c.drawPath(path,stroke=1,fill=0)
  c.setFont('Helvetica',7); c.setFillColorRGB(.38,.41,.44); c.drawString(left,top-96*mm,f'{width} x {height} units maximum footprint')
 c.setStrokeColorRGB(.25,.28,.3); c.setLineWidth(.7); x=12*mm; y=12*mm; c.line(x,y,x+50*mm,y); c.line(x,y-2*mm,x,y+2*mm); c.line(x+50*mm,y-2*mm,x+50*mm,y+2*mm)
 c.setFont('Helvetica',8); c.setFillColorRGB(.25,.28,.3); c.drawString(x+53*mm,y-1*mm,'50 mm print check  |  A3 landscape, print at 100% / actual size'); c.drawRightString(W-12*mm,y-1*mm,f'{p} / {len(pages)}'); c.showPage()
c.save()
doc=pdfium.PdfDocument(out)
for i in range(len(doc)):
 page=doc[i]; page.render(scale=1).to_pil().save(r'C:\Users\wilfr\Documents\HTL_GameDev_Workshop\corridor_preview_%s.png'%(i+1))
print(out, len(doc))
