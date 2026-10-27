// Construct the model transformation matrix. The moon should orbit around the
// origin. The other object should stay still.
//
// Inputs:
//   is_moon  whether we're considering the moon
//   time  seconds on animation clock
// Returns affine model transformation as 4x4 matrix
//
// expects: identity, rotate_about_y, translate, PI
mat4 model(bool is_moon, float time)
{
  /////////////////////////////////////////////////////////////////////////////
  // Replace with your code 
   if(is_moon) {
       float angle = 2.0 * M_PI * time / 4.0;
       mat4 shrink = uniform_scale(0.3);
       mat4 move_out = translate(vec3(2.0, 0.0, 0.0));
       mat4 spin = rotate_about_y(angle);
       return spin * move_out * shrink;
   }
    return identity();
  /////////////////////////////////////////////////////////////////////////////
}
