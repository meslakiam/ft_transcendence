// TestBed = a mini Angular environment to create components inside tests
import { TestBed } from '@angular/core/testing';
// the component we are testing
import { App } from './app';

// groups all tests about App
describe('App', () => {
  // runs before every test
  beforeEach(async () => {
    // build a test module that contains the App component
    await TestBed.configureTestingModule({
      imports: [App],
    })
      // compile its template and styles
      .compileComponents();
  });

  // test 1: the component can be created
  it('should create the app', () => {
    // fixture = wrapper around the created component + its DOM
    const fixture = TestBed.createComponent(App);
    // the actual App class instance
    const app = fixture.componentInstance;
    // passes if app is not null/undefined
    expect(app).toBeTruthy();
  });

  // test 2: will FAIL now, the template has no <h1> anymore (left over from the default project)
  it('should render title', async () => {
    const fixture = TestBed.createComponent(App);
    // wait until rendering/change detection is done
    await fixture.whenStable();
    // the component's root DOM element
    const compiled = fixture.nativeElement as HTMLElement;
    // looks for an <h1> containing that text
    expect(compiled.querySelector('h1')?.textContent).toContain('Hello, angularMat');
  });
});
