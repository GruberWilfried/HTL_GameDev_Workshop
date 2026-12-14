from reportlab.pdfgen import canvas
from reportlab.lib.units import mm
from reportlab.lib.pagesizes import A3, landscape
from reportlab.lib.colors import Color
import pypdfium2 as pdfium
out=r'C:\Users\wilfr\Documents\HTL_GameDev_Workshop\Room_Prototyping_A3.pdf'
W,H=landscape(A3); c=canvas.Canvas(out,pagesize=(W,H))
pages=[('RECTANGULAR ROOMS', [('Small square',[(0,0),(6,0),(6,6),(0,6)]),('Medium square',[(0,0),(10,0),(10,10),(0,10)]),('Large square',[(0,0),(14,0),(14,14),(0,14)]),('Narrow room',[(0,0),(5,0),(5,14),(0,14)]),('Long hall',[(0,0),(19,0),(19,6),(0,6)]),('Grand hall',[(0,0),(19,0),(19,12),(0,12)])]),('CORNERS AND ALCOVES',[('L - compact',[(0,0),(12,0),(12,5),(5,5),(5,12),(0,12)]),('L - wide',[(0,0),(18,0),(18,6),(7,6),(7,12),(0,12)]),('U - courtyard',[(0,0),(18,0),(18,12),(13,12),(13,5),(5,5),(5,12),(0,12)]),('T - chamber',[(0,7),(6,7),(6,0),(12,0),(12,7),(18,7),(18,12),(0,12)]),('Side alcove',[(0,0),(16,0),(16,10),(11,10),(11,14),(5,14),(5,10),(0,10)]),('Stepped room',[(0,0),(13,0),(13,4),(17,4),(17,10),(10,10),(10,14),(0,14)])]),('ANGLED AND ORGANIC ROOMS',[('Octagon',[(4,0),(10,0),(14,4),(14,10),(10,14),(4,14),(0,10),(0,4)]),('Hexagon',[(4,0),(14,0),(18,6),(14,12),(4,12),(0,6)]),('Trapezoid',[(0,0),(18,0),(14,12),(4,12)]),('Diamond',[(9,0),(18,7),(9,14),(0,7)]),('Cave chamber',[(3,0),(11,0),(16,3),(18,8),(14,13),(7,14),(1,10),(0,4)]),('Bent cavern',[(0,2),(4,0),(10,1),(12,5),(17,6),(18,11),(14,14),(9,12),(7,8),(2,8)])]),('INTERSECTIONS AND SPECIALS',[('Crossroads',[(6,0),(12,0),(12,4),(18,4),(18,10),(12,10),(12,14),(6,14),(6,10),(0,10),(0,4),(6,4)]),('Offset junction',[(0,0),(7,0),(7,5),(18,5),(18,11),(12,11),(12,14),(6,14),(6,6),(0,6)]),('Twin chambers',[(0,0),(7,0),(7,4),(11,4),(11,0),(18,0),(18,12),(11,12),(11,8),(7,8),(7,12),(0,12)]),('Arena with wings',[(0,4),(4,4),(4,0),(14,0),(14,4),(18,4),(18,10),(14,10),(14,14),(4,14),(4,10),(0,10)]),('Zigzag',[(0,0),(10,0),(10,4),(16,4),(16,14),(10,14),(10,10),(4,10),(4,6),(0,6)]),('Irregular arena',[(0,0),(13,0),(13,3),(18,3),(18,10),(15,10),(15,14),(6,14),(6,11),(0,11)])])]
for p,(title,items) in enumerate(pages,1):
 c.setFillColorRGB(.08,.12,.17); c.setFont('Helvetica-Bold',18); c.drawString(12*mm,H-16*mm,'LEVEL DESIGN / ROOM KIT')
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
 page=doc[i]; page.render(scale=1).to_pil().save(r'C:\Users\wilfr\Documents\HTL_GameDev_Workshop\room_preview_%s.png'%(i+1))
print(out, len(doc))
